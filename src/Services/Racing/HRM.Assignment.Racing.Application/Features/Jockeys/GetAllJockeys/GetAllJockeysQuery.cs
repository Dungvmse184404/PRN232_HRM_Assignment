using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.GetAllJockeys;

/// <summary>FR-22: Admin xem danh sách toàn bộ jockey trong hệ thống.</summary>
public sealed record GetAllJockeysQuery(
    string? Search,
    JockeyStatus? Status,
    int PageNumber,
    int PageSize) : IQuery<PagedResult<JockeyDto>>;
