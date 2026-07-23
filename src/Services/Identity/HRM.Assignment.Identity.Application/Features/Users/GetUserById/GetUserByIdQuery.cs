using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Application.Common.Messaging;
using HRM.Assignment.Identity.Application.Common.Models;
using HRM.Assignment.Identity.Domain.Users;

namespace HRM.Assignment.Identity.Application.Features.Users.GetUserById;

public sealed record GetUserByIdQuery(Guid Id) : IQuery<UserDto>;

internal sealed class GetUserByIdQueryHandler(IUserQueries queries, IHorseLookupClient horseLookup)
    : IQueryHandler<GetUserByIdQuery, UserDto>
{
    public async Task<Result<UserDto>> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        var user = await queries.GetByIdAsync(query.Id, cancellationToken);
        if (user is null)
            return Result.Failure<UserDto>(UserErrors.NotFound(query.Id));

        // Enrich with active horse count via gRPC (best-effort - see GrpcHorseLookupClient).
        var horseCount = await horseLookup.CountActiveHorsesByOwnerAsync(user.Id, cancellationToken);
        return user with { HorseCount = horseCount };
    }
}
