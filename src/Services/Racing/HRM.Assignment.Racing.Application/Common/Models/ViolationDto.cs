using System;

namespace HRM.Assignment.Racing.Application.Common.Models;

public sealed record ViolationDto(Guid Id, Guid RaceId, Guid? RaceEntryId, Guid? JockeyId, string Type, short Severity, string SeverityName, string? Penalty, string? Note, Guid RecordedBy, DateTime RecordedAtUtc);
