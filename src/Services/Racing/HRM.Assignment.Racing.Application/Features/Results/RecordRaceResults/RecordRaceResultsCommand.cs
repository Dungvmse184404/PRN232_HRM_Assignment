using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Results.RecordRaceResults;

public sealed record RecordRaceResultsCommand(
    Guid RaceId,
    IReadOnlyList<RecordRaceResultItem> Results) : ICommand;

public sealed record RecordRaceResultItem(
    Guid RaceEntryId,
    int FinishPosition,
    int? FinishTimeMs);