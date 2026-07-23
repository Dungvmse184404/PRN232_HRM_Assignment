using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.GetMyHorseResults;

/// <summary>FR-31 - Horse Owner xem kết quả/xếp hạng/tiền thưởng của ngựa mình. Chỉ tính result Published.</summary>
public sealed record GetMyHorseResultsQuery(
    Guid HorseId, Guid? TournamentId, int PageNumber, int PageSize) : IQuery<HorseResultsDto>;

internal sealed class GetMyHorseResultsHandler(
    IResultQueries results,
    IRaceEntryQueries entries,
    ICurrentUser currentUser) : IQueryHandler<GetMyHorseResultsQuery, HorseResultsDto>
{
    public async Task<Result<HorseResultsDto>> Handle(GetMyHorseResultsQuery query, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } ownerId)
            return Result.Failure<HorseResultsDto>(Error.Unauthorized("Chưa đăng nhập."));

        // Racing không có registry ownership độc lập cho Horse - chỉ biết ownership qua RaceEntry.OwnerUserId
        // (snapshot lúc đăng ký đua). Ngựa chưa từng đua sẽ không xác minh được và bị từ chối như "not owner"
        // (fail-closed) - không giả lập ownership.
        var owned = await entries.GetEntriesAsync(
            raceId: null, horseId: query.HorseId, ownerUserId: ownerId, jockeyId: null, status: null,
            pageNumber: 1, pageSize: 1, cancellationToken: cancellationToken);

        if (owned.TotalCount == 0)
            return Result.Failure<HorseResultsDto>(new Error(
                "Horse.NotOwner", "Ngựa này không thuộc sở hữu của bạn hoặc chưa từng tham gia cuộc đua nào."));

        return await results.GetHorseResultsAsync(
            query.HorseId, query.TournamentId, query.PageNumber, query.PageSize, cancellationToken);
    }
}
