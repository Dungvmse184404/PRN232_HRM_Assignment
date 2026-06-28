using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.GetInvitationsByHorse;

/// <summary>FR-17: Horse Owner xem danh sách lời mời jockey của ngựa mình.</summary>
public sealed record GetInvitationsByHorseQuery(
    Guid? HorseId,
    InvitationStatus? Status,
    int PageNumber,
    int PageSize) : IQuery<PagedResult<JockeyInvitationDto>>;
