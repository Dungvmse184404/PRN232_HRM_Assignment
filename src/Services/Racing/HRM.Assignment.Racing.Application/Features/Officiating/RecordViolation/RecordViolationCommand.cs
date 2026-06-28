using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Officiating.RecordViolation;

public sealed record RecordViolationCommand(Guid RaceId, Guid? RaceEntryId, Guid? JockeyId, string Type, ViolationSeverity Severity, string? Penalty, string? Note) : ICommand;
