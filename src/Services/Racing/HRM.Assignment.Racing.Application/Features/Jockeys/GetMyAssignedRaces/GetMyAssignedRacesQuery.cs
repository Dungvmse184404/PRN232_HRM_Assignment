using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.GetMyAssignedRaces;

/// <summary>FR-21: Jockey xem các cuộc đua được phân công và thông tin ngựa điều khiển.</summary>
public sealed record GetMyAssignedRacesQuery(int PageNumber, int PageSize)
    : IQuery<PagedResult<JockeyInvitationDto>>;
