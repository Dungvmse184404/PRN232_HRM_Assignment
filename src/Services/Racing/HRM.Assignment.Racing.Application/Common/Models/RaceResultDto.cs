using System;

namespace HRM.Assignment.Racing.Application.Common.Models;

public sealed record RaceResultDto(Guid Id, Guid RaceId, Guid RaceEntryId, Guid HorseId, Guid? JockeyId, int? FinishPosition, int? FinishTimeMs, short Status, string StatusName, Guid? ConfirmedBy, DateTime? ConfirmedAtUtc);
