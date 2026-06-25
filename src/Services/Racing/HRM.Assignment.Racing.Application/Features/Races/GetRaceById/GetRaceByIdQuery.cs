using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Features.Races.GetRaceById;

public sealed record GetRaceByIdQuery(Guid RaceId) : IQuery<RaceDto>;

internal sealed class GetRaceByIdHandler(IRaceQueries queries)
    : IQueryHandler<GetRaceByIdQuery, RaceDto>
{
    public async Task<Result<RaceDto>> Handle(GetRaceByIdQuery query, CancellationToken cancellationToken)
    {
        var race = await queries.GetByIdAsync(query.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure<RaceDto>(RaceErrors.NotFound(query.RaceId));

        return race;
    }
}
