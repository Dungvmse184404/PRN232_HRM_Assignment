using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Results;

namespace HRM.Assignment.Racing.Application.Features.Results.RecordRaceResults;

internal sealed class RecordRaceResultsHandler(
    IRaceRepository races,
    IRaceEntryRepository entries,
    IOfficiatingRepository officiating,
    IResultRepository results,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<RecordRaceResultsCommand>
{
    public async Task<Result> Handle(RecordRaceResultsCommand command, CancellationToken cancellationToken)
    {
        // 1. Phải đăng nhập.
        if (currentUser.UserId is not { } refereeId)
            return Result.Failure(Error.Unauthorized("Chưa đăng nhập."));

        // 2. Cuộc đua phải tồn tại.
        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure(RaceErrors.NotFound(command.RaceId));

        // 3. Cuộc đua bị hủy thì không được ghi nhận kết quả.
        if (race.Status == RaceStatus.Cancelled)
            return Result.Failure(new Error("Race.Cancelled", "Cuộc đua đã bị hủy."));

        // 4. Chỉ ghi nhận kết quả sau khi cuộc đua đã kết thúc.
        if (race.Status != RaceStatus.Finished)
            return Result.Failure(new Error("Race.NotFinished", "Cuộc đua chưa kết thúc."));

        // 4b. Nếu cuộc đua có vòng đua thì phải ghi nhận theo từng vòng (RecordRoundResults) để tự tính
        // điểm/hạng - không cho nhập tay hạng cả cuộc đua nữa (tránh mâu thuẫn dữ liệu).
        if (race.Rounds.Count > 0)
            return Result.Failure(new Error(
                "Result.UseRoundResults",
                "Cuộc đua này có vòng đua - vui lòng ghi nhận kết quả theo từng vòng."));

        // 5. Admin can thiệp mọi cuộc đua không cần được mời; referee thì chỉ cuộc đua được phân công.
        if (!currentUser.IsInRole("Admin") &&
            !await officiating.ExistsAssignmentAsync(command.RaceId, refereeId, cancellationToken))
            return Result.Failure(new Error("Referee.Forbidden", "Bạn không được phân công cho cuộc đua này."));

        // 6. Chống nhập trùng: mỗi cuộc đua chỉ nhập kết quả một lần (cũng chặn nhập lại sau khi FR-27 đã xác nhận,
        // vì khi đó RaceResult của cuộc đua đã tồn tại).
        if (await results.HasResultsAsync(command.RaceId, cancellationToken))
            return Result.Failure(new Error("Result.Conflict", "Cuộc đua này đã có kết quả."));

        // 7. Tải toàn bộ entry của cuộc đua một lần (tránh N+1 query).
        var raceEntries = await entries.GetByRaceIdAsync(command.RaceId, cancellationToken);
        var entriesById = raceEntries.ToDictionary(e => e.Id);

        // 8. Kiểm tra từng dòng: entry phải thuộc đúng cuộc đua và ở trạng thái Confirmed.
        foreach (var item in command.Results)
        {
            if (!entriesById.TryGetValue(item.RaceEntryId, out var entry))
                return Result.Failure(new Error(
                    "RaceEntry.Invalid",
                    $"Lượt đăng ký '{item.RaceEntryId}' không thuộc cuộc đua này."));

            if (entry.Status != EntryStatus.Confirmed)
                return Result.Failure(RaceEntryErrors.WrongStatus);
        }

        // 9. Nhập một lần duy nhất cho toàn bộ cuộc đua: phải đủ tất cả entry đã Confirmed, không thiếu không thừa.
        var confirmedEntryIds = raceEntries
            .Where(e => e.Status == EntryStatus.Confirmed)
            .Select(e => e.Id)
            .ToHashSet();
        var submittedEntryIds = command.Results.Select(r => r.RaceEntryId).ToHashSet();
        if (!confirmedEntryIds.SetEquals(submittedEntryIds))
            return Result.Failure(new Error(
                "Result.IncompleteEntries",
                "Phải nhập đủ kết quả cho tất cả lượt đăng ký đã xác nhận của cuộc đua."));

        // 10. Mọi kiểm tra đã qua - tạo và lưu toàn bộ RaceResult trong MỘT transaction.
        foreach (var item in command.Results)
        {
            var entry = entriesById[item.RaceEntryId];
            var result = RaceResult.Create(command.RaceId, entry.Id, entry.HorseId, entry.JockeyId);
            result.RecordFinish(item.FinishPosition, item.FinishTimeMs);
            results.AddRaceResult(result);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}