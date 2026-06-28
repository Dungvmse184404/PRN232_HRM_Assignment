using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.UpdateJockeyStatus;

/// <summary>FR-22: Admin thay đổi trạng thái jockey (Active/Inactive).</summary>
public sealed record UpdateJockeyStatusCommand(Guid JockeyId, JockeyStatus Status) : ICommand;
