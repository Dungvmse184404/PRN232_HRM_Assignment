using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Results.PublishRaceResults;

public sealed record PublishRaceResultsCommand(
    Guid RaceId,
    string? Note,
    IReadOnlyList<PublishPrizeItem> Prizes) : ICommand;

public sealed record PublishPrizeItem(int Rank, decimal Amount);
