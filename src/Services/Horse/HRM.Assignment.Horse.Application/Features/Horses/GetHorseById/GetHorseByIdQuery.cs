using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Application.Common.Messaging;
using HRM.Assignment.Horse.Application.Common.Models;
using HRM.Assignment.Horse.Domain.Horses;

namespace HRM.Assignment.Horse.Application.Features.Horses.GetHorseById;

public sealed record GetHorseByIdQuery(Guid Id) : IQuery<HorseDto>;

internal sealed class GetHorseByIdQueryHandler(IHorseQueries queries, IUserLookupClient userLookup)
    : IQueryHandler<GetHorseByIdQuery, HorseDto>
{
    public async Task<Result<HorseDto>> Handle(GetHorseByIdQuery query, CancellationToken cancellationToken)
    {
        var horse = await queries.GetByIdAsync(query.Id, cancellationToken);
        if (horse is null)
            return Result.Failure<HorseDto>(HorseErrors.NotFound(query.Id));

        // Enrich with owner info via gRPC (best-effort — see GrpcUserLookupClient).
        var owners = await userLookup.GetOwnersByIdsAsync([horse.OwnerUserId], cancellationToken);
        if (owners.TryGetValue(horse.OwnerUserId, out var owner))
            horse = horse with { OwnerEmail = owner.Email, OwnerFullName = owner.FullName };

        return horse;
    }
}
