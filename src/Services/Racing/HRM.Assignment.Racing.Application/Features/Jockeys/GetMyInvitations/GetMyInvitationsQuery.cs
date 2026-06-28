using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.GetMyInvitations;

/// <summary>FR-18: Jockey xem các lời mời điều khiển ngựa của mình.</summary>
public sealed record GetMyInvitationsQuery(
    InvitationStatus? Status,
    int PageNumber,
    int PageSize) : IQuery<PagedResult<JockeyInvitationDto>>;
