using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Prizes;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Results;
using HRM.Assignment.Racing.Domain.Tournaments;

namespace HRM.Assignment.Racing.Application.Features.Results.PublishRaceResults;

internal sealed class PublishRaceResultsHandler(
    IRaceRepository races,
    IRaceEntryRepository entries,
    IResultRepository results,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<PublishRaceResultsCommand>
{
    public async Task<Result> Handle(PublishRaceResultsCommand command, CancellationToken cancellationToken)
    {
        // 1. Phải đăng nhập (Admin - enforced ở controller qua [Authorize(Roles = "Admin")]).
        if (currentUser.UserId is not { } adminId)
            return Result.Failure(Error.Unauthorized("Chưa đăng nhập."));

        // 2. Race tồn tại.
        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure(new Error("Race.NotFound", $"Không tìm thấy cuộc đua '{command.RaceId}'."));

        // 3. Race không Cancelled.
        if (race.Status == RaceStatus.Cancelled)
            return Result.Failure(new Error("Race.Cancelled", "Cuộc đua đã bị hủy."));

        // 4. Race đã Finished (không có RaceStatus.Published riêng - trạng thái công bố nằm ở RaceResult.Status).
        if (race.Status != RaceStatus.Finished)
            return Result.Failure(new Error("Race.NotFinished", "Cuộc đua chưa kết thúc."));

        // 5. Phải có RaceResult.
        var raceResults = (await results.GetRaceResultsByRaceAsync(command.RaceId, cancellationToken)).ToList();
        if (raceResults.Count == 0)
            return Result.Failure(new Error("Result.NotFound", "Cuộc đua chưa có kết quả để công bố."));

        // 6/7. Tất cả phải đã RefereeConfirmed - không được còn Pending.
        if (raceResults.Any(r => r.Status == ResultStatus.Pending))
            return Result.Failure(new Error("Result.NotConfirmed", "Còn kết quả chưa được referee xác nhận (FR-27)."));

        // 8/9. Chưa publish lần nào - không publish hai lần.
        if (raceResults.Any(r => r.Status == ResultStatus.Published))
            return Result.Failure(new Error("Result.AlreadyPublished", "Kết quả cuộc đua này đã được công bố."));

        // 10. RaceEntry/HorseId/JockeyId phải nhất quán với RaceResult (đề phòng entry bị đổi jockey sau khi record).
        var raceEntries = await entries.GetByRaceIdAsync(command.RaceId, cancellationToken);
        var entriesById = raceEntries.ToDictionary(e => e.Id);
        foreach (var r in raceResults)
        {
            if (!entriesById.TryGetValue(r.RaceEntryId, out var entry) ||
                entry.HorseId != r.HorseId || entry.JockeyId != r.JockeyId)
                return Result.Failure(new Error(
                    "Result.NotFound",
                    $"Kết quả '{r.Id}' không còn nhất quán với lượt đăng ký hiện tại."));
        }

        // 11. Rank hợp lệ: mỗi rank trong request phải khớp một FinishPosition có thật.
        var validRanks = raceResults.Where(r => r.FinishPosition.HasValue).Select(r => r.FinishPosition!.Value).ToHashSet();
        var invalidPrize = command.Prizes.FirstOrDefault(p => !validRanks.Contains(p.Rank));
        if (invalidPrize is not null)
            return Result.Failure(new Error(
                "Prize.InvalidAmount",
                $"Không có kết quả nào ở hạng {invalidPrize.Rank} của cuộc đua này."));

        var winner = raceResults.FirstOrDefault(r => r.FinishPosition == 1);
        if (winner is null)
            return Result.Failure(new Error("Result.NotFound", "Không xác định được ngựa về nhất (hạng 1) của cuộc đua."));

        // ---- Mọi validation đã qua - bắt đầu mutate, atomic trong MỘT transaction ----

        // Bước 3: mark toàn bộ RaceResult Published.
        foreach (var r in raceResults)
            r.Publish();

        // Bước 4: cập nhật/tạo TournamentStanding theo (TournamentId, HorseId) - 1 row/ngựa trong giải.
        var standings = await results.GetStandingsByTournamentAsync(race.TournamentId, cancellationToken);
        var standingsByHorse = standings
            .Where(s => s.HorseId.HasValue)
            .ToDictionary(s => s.HorseId!.Value);

        foreach (var r in raceResults)
        {
            var points = r.FinishPosition switch { 1 => 3, 2 => 2, 3 => 1, _ => 0 };
            var won = r.FinishPosition == 1;

            if (standingsByHorse.TryGetValue(r.HorseId, out var standing))
            {
                standing.Update(standing.Points + points, standing.Wins + (won ? 1 : 0), standing.Rank);
            }
            else
            {
                var newStanding = new TournamentStanding(Guid.NewGuid(), race.TournamentId, r.HorseId, r.JockeyId);
                newStanding.Update(points, won ? 1 : 0, null);
                results.AddStanding(newStanding);
                standingsByHorse[r.HorseId] = newStanding;
            }
        }

        // Bước 5: tạo Prize theo rank (rank không có trong request không tạo Prize - được coi là 0 khi truy vấn).
        foreach (var prize in command.Prizes)
        {
            var awardedResult = raceResults.First(r => r.FinishPosition == prize.Rank);
            var entry = entriesById[awardedResult.RaceEntryId];
            results.AddPrize(Prize.Award(
                race.TournamentId, race.Id, awardedResult.RaceEntryId, awardedResult.HorseId, entry.OwnerUserId,
                prize.Rank, prize.Amount));
        }

        // Bước 5b: cuộc đua đã hoàn tất - đánh dấu tất cả vòng đua Finished để trang giám sát
        // không còn hiển thị trạng thái "Chờ" (Pending) sau khi chốt kết quả.
        race.FinishAllRounds();

        // Bước 6: raise domain event TRƯỚC SaveChanges - dispatcher publish SAU khi transaction commit thành công
        // (RacingDbContext.SaveChangesAsync override - "commit xong mới dispatch").
        race.RaiseResultsPublished(winner.HorseId);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
