using HRM.Assignment.Racing.Domain.Enums;
using System;
using System.Collections.Generic;

namespace HRM.Assignment.Racing.Application.Common.Models;

public sealed record AssignedRaceDto(
    Guid Id,
    Guid RaceId,
    Guid RefereeUserId,
    string RaceName,
    DateTime ScheduledStart,
    AssignmentStatus Status,
    DateTime AssignedAtUtc,
    IEnumerable<AssignedRaceEntryDto> Entries,
    Guid TournamentId = default,
    string? TournamentName = null);

public sealed record AssignedRaceEntryDto(
    Guid RaceEntryId,
    Guid HorseId,
    string? HorseName,
    Guid? JockeyId,
    string? JockeyName,
    short? InspectionResult,
    string? InspectionNote);
