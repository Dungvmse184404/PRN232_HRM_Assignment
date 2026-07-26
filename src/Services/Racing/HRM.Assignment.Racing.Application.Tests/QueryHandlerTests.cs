using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Application.Features.Jockeys.GetMyPerformance;
using HRM.Assignment.Racing.Application.Features.RaceEntries.GetMyHorseResults;
using HRM.Assignment.Racing.Application.Features.Results.GetRaceResults;
using HRM.Assignment.Racing.Application.Tests.Fakes;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Jockeys;
using Xunit;

namespace HRM.Assignment.Racing.Application.Tests;

/// <summary>No-op jockey repository for tests that don't exercise jockey-name enrichment.</summary>
internal sealed class FakeJockeyRepository : IJockeyRepository
{
    public Task<Jockey?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult<Jockey?>(null);

    public Task<Jockey?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => Task.FromResult<Jockey?>(null);

    public Task<IReadOnlyDictionary<Guid, string>> GetNamesByIdsAsync(
        IReadOnlyCollection<Guid> jockeyIds, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyDictionary<Guid, string>>(new Dictionary<Guid, string>());

    public void Add(Jockey jockey) { }
}

public sealed class GetRaceResultsHandlerTests
{
    [Fact]
    public async Task Handle_UnpublishedResults_SpectatorRejected()
    {
        var raceId = Guid.NewGuid();
        var resultQueries = new FakeResultQueries
        {
            RaceResultsSummary = new RaceResultsSummaryDto(
                raceId, Guid.NewGuid(), (short)ResultStatus.RefereeConfirmed, "RefereeConfirmed",
                IsOfficial: false, PublishedAtUtc: null, Results: Array.Empty<RaceResultRowDto>())
        };
        var officiating = new FakeOfficiatingRepository();
        var currentUser = new FakeCurrentUser(Guid.NewGuid()); // no privileged role, not assigned

        var handler = new GetRaceResultsHandler(resultQueries, officiating, new FakeJockeyRepository(), currentUser);
        var result = await handler.Handle(new GetRaceResultsQuery(raceId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Result.NotPublished", result.Error.Code);
        Assert.False(resultQueries.LastIncludeUnpublished);
    }

    [Fact]
    public async Task Handle_UnpublishedResults_AdminCanSee()
    {
        var raceId = Guid.NewGuid();
        var resultQueries = new FakeResultQueries
        {
            RaceResultsSummary = new RaceResultsSummaryDto(
                raceId, Guid.NewGuid(), (short)ResultStatus.RefereeConfirmed, "RefereeConfirmed",
                IsOfficial: false, PublishedAtUtc: null, Results: Array.Empty<RaceResultRowDto>())
        };
        var officiating = new FakeOfficiatingRepository();
        var currentUser = new FakeCurrentUser(Guid.NewGuid(), "Admin");

        var handler = new GetRaceResultsHandler(resultQueries, officiating, new FakeJockeyRepository(), currentUser);
        var result = await handler.Handle(new GetRaceResultsQuery(raceId), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(resultQueries.LastIncludeUnpublished);
    }
}

public sealed class GetMyHorseResultsHandlerTests
{
    [Fact]
    public async Task Handle_HorseNotOwnedByCaller_ReturnsFailure()
    {
        var entryQueries = new FakeRaceEntryQueries { OwnedEntryCount = 0 };
        var resultQueries = new FakeResultQueries();
        var currentUser = new FakeCurrentUser(Guid.NewGuid());

        var handler = new GetMyHorseResultsHandler(resultQueries, entryQueries, currentUser);
        var result = await handler.Handle(new GetMyHorseResultsQuery(Guid.NewGuid(), null, 1, 20), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Horse.NotOwner", result.Error.Code);
    }

    [Fact]
    public async Task Handle_HorseOwnedByCaller_Succeeds()
    {
        var horseId = Guid.NewGuid();
        var entryQueries = new FakeRaceEntryQueries { OwnedEntryCount = 1 };
        var resultQueries = new FakeResultQueries
        {
            HorseResults = new HorseResultsDto(
                horseId,
                new HorseResultsSummaryDto(1, 1, 1, 3, 5_000_000m),
                Array.Empty<HorseResultRowDto>(),
                1, 20, 1, null)
        };
        var currentUser = new FakeCurrentUser(Guid.NewGuid());

        var handler = new GetMyHorseResultsHandler(resultQueries, entryQueries, currentUser);
        var result = await handler.Handle(new GetMyHorseResultsQuery(horseId, null, 1, 20), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(horseId, result.Value.HorseId);
    }
}

public sealed class GetMyPerformanceHandlerTests
{
    [Fact]
    public async Task Handle_NoJockeyProfile_ReturnsFailure()
    {
        var jockeyQueries = new FakeJockeyQueries { JockeyForUser = null };
        var resultQueries = new FakeResultQueries();
        var currentUser = new FakeCurrentUser(Guid.NewGuid());

        var handler = new GetMyPerformanceHandler(resultQueries, jockeyQueries, currentUser);
        var result = await handler.Handle(new GetMyPerformanceQuery(null), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Jockey.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Handle_MapsUserIdToOwnJockeyId_NotSomeoneElses()
    {
        var userId = Guid.NewGuid();
        var jockeyId = Guid.NewGuid(); // Deliberately distinct from userId to prove correct mapping is used.
        var jockeyQueries = new FakeJockeyQueries
        {
            JockeyForUser = new JockeyDto(jockeyId, userId, "Jockey A", null, null, null,
                (short)JockeyStatus.Active, "Active", 0, 0, DateTime.UtcNow)
        };
        var resultQueries = new FakeResultQueries
        {
            JockeyPerformance = new JockeyPerformanceDto(jockeyId, 0, 0, 0, 0, 0, 0, 0, Array.Empty<HorseResultRowDto>(), null)
        };
        var currentUser = new FakeCurrentUser(userId);

        var handler = new GetMyPerformanceHandler(resultQueries, jockeyQueries, currentUser);
        var result = await handler.Handle(new GetMyPerformanceQuery(null), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(jockeyId, resultQueries.LastRequestedJockeyId);
        Assert.NotEqual(userId, resultQueries.LastRequestedJockeyId);
    }
}
