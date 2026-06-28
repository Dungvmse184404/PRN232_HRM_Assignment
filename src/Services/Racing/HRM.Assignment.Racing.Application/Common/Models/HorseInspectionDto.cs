using System;

namespace HRM.Assignment.Racing.Application.Common.Models;

public sealed record HorseInspectionDto(Guid Id, Guid RaceEntryId, Guid RefereeUserId, short Result, string ResultName, string? Note, DateTime InspectedAtUtc);
