using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Results;

namespace HRM.Assignment.Racing.Application.Features.Results.RecordRoundResults;

internal sealed class RecordRoundResultsHandler(
    IRaceRepository races,
    IRaceEntryRepository entries,
    IOfficiatingRepository officiating,
    IResultRepository results,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<RecordRoundResultsCommand>
{
    public async Task<Result> Handle(RecordRoundResultsCommand command, CancellationToken cancellationToken)
    {
        // 1. Phải đăng nhập.
        if (currentUser.UserId is not { } userId)
            return Result.Failure(Error.Unauthorized("Chưa đăng nhập."));

        // 2. Cuộc đua phải tồn tại, và vòng đua phải thuộc đúng cuộc đua.
        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure(RaceErrors.NotFound(command.RaceId));

        var round = race.Rounds.FirstOrDefault(r => r.Id == command.RoundId);
        if (round is null)
            return Result.Failure(new Error("Round.NotFound", "Vòng đua không thuộc cuộc đua này."));

        if (race.Status == RaceStatus.Cancelled)
            return Result.Failure(new Error("Race.Cancelled", "Cuộc đua đã bị hủy."));

        // 3. Admin hoặc referee được phân công cho cuộc đua này mới được ghi nhận/sửa.
        var isPrivileged = currentUser.IsInRole("Admin");
        if (!isPrivileged)
            isPrivileged = await officiating.ExistsAssignmentAsync(command.RaceId, userId, cancellationToken);
        if (!isPrivileged)
            return Result.Failure(new Error("Referee.Forbidden", "Bạn không được phân công cho cuộc đua này."));

        // 4. Nếu kết quả cả cuộc đua đã công bố (Published) thì khóa, không cho sửa vòng nữa.
        var existingRaceResults = (await results.GetRaceResultsByRaceAsync(command.RaceId, cancellationToken))
            .ToDictionary(r => r.RaceEntryId);
        if (existingRaceResults.Values.Any(r => r.Status == ResultStatus.Published))
            return Result.Failure(new Error("Result.Published", "Kết quả cuộc đua đã công bố, không thể sửa."));

        // 5. Tải toàn bộ entry của cuộc đua (tránh N+1), kiểm tra từng dòng thuộc đúng cuộc đua và Confirmed.
        var raceEntries = await entries.GetByRaceIdAsync(command.RaceId, cancellationToken);
        var entriesById = raceEntries.ToDictionary(e => e.Id);

        foreach (var item in command.Results)
        {
            if (!entriesById.TryGetValue(item.RaceEntryId, out var entry))
                return Result.Failure(new Error(
                    "RaceEntry.Invalid",
                    $"Lượt đăng ký '{item.RaceEntryId}' không thuộc cuộc đua này."));

            if (entry.Status != EntryStatus.Confirmed)
                return Result.Failure(RaceEntryErrors.WrongStatus);
        }

        // 6. Phải nhập đủ tất cả entry đã Confirmed cho vòng này, không thiếu không thừa.
        var confirmedEntryIds = raceEntries
            .Where(e => e.Status == EntryStatus.Confirmed)
            .Select(e => e.Id)
            .ToHashSet();
        var submittedEntryIds = command.Results.Select(r => r.RaceEntryId).ToHashSet();
        if (!confirmedEntryIds.SetEquals(submittedEntryIds))
            return Result.Failure(new Error(
                "Result.IncompleteEntries",
                "Phải nhập đủ kết quả cho tất cả lượt đăng ký đã xác nhận của vòng đua."));

        // 7. Upsert kết quả của vòng này. Dùng lại danh sách toàn bộ vòng của cuộc đua (đã tải từ DB) làm
        // nền, rồi cập nhật/thêm trong bộ nhớ - tránh phải query lại (entity vừa Add() chưa SaveChanges
        // sẽ không xuất hiện nếu query lại DB).
        var allRoundResults = (await results.GetRoundResultsByRaceAsync(command.RaceId, cancellationToken)).ToList();
        var existingByKey = allRoundResults.ToDictionary(r => (r.RoundId, r.RaceEntryId));

        foreach (var item in command.Results)
        {
            var entry = entriesById[item.RaceEntryId];
            var points = RoundPoints.For(item.FinishPosition);

            if (existingByKey.TryGetValue((command.RoundId, item.RaceEntryId), out var existing))
            {
                existing.UpdateFinish(item.FinishPosition, points);
            }
            else
            {
                var created = RaceRoundResult.Create(command.RoundId, entry.Id, entry.HorseId, entry.JockeyId, item.FinishPosition, points);
                results.AddRoundResult(created);
                allRoundResults.Add(created);
            }
        }

        // 8. Cộng dồn điểm các vòng theo từng entry để suy ra hạng của cả cuộc đua (chỉ áp dụng cho vòng
        // đua; công thức 3/2/1 cấp giải đấu dựa trên hạng cuộc đua này giữ nguyên, không đổi).
        var totalsByEntry = allRoundResults
            .GroupBy(r => r.RaceEntryId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Points));

        var ranked = totalsByEntry
            .OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key) // tie-break ổn định, tránh thứ tự đổi ngẫu nhiên giữa các lần gọi
            .ToList();

        for (var i = 0; i < ranked.Count; i++)
        {
            var (entryId, _) = ranked[i];
            var rank = i + 1;
            var entry = entriesById.TryGetValue(entryId, out var e) ? e : null;
            if (entry is null) continue; // an toàn: bỏ qua nếu entry không thuộc race này (không nên xảy ra)

            if (existingRaceResults.TryGetValue(entryId, out var raceResult))
            {
                if (raceResult.FinishPosition != rank)
                {
                    raceResult.RecordFinish(rank, raceResult.FinishTimeMs);
                    raceResult.ResetToPending(); // hạng đổi sau khi đã Confirm -> buộc referee xác nhận lại
                }
            }
            else
            {
                var newResult = RaceResult.Create(command.RaceId, entry.Id, entry.HorseId, entry.JockeyId);
                newResult.RecordFinish(rank, null);
                results.AddRaceResult(newResult);
                existingRaceResults[entryId] = newResult;
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
