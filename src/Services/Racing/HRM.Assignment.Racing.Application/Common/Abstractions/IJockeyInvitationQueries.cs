using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IJockeyInvitationQueries
{
    Task<PagedResult<JockeyInvitationDto>> GetInvitationsAsync(
        Guid? raceId,
        Guid? jockeyId,
        Guid? horseId,
        Guid? ownerUserId,
        InvitationStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<JockeyInvitationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
