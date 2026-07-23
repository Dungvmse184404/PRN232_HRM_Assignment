using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents;
using HRM.Assignment.BuildingBlocks.EventBus.Abstractions;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Jockeys;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Results;
using HRM.Assignment.Racing.Domain.Tournaments;
using HRM.Assignment.Racing.Infrastructure.Persistence;
using HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HRM.Assignment.Racing.Application.Tests;

public sealed class ResultQueriesTests
{
    private sealed class NoOpEventBus : IEventBus
    {
        public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
            where TEvent : IntegrationEvent => Task.CompletedTask;
    }

    private static RacingDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<RacingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new RacingDbContext(options, new DomainEventDispatcher(new NoOpEventBus()));
    }

    [Fact]
    public async Task GetTournamentStandingsAsync_SortsByPointsThenWinsThenTop3ThenHorseId()
    {
        await using var context = CreateContext();
        var tournamentId = Guid.NewGuid();

        // Horse A: 3 points, 1 win. Horse B: 3 points, 0 wins (tie on points, A should rank above B on Wins).
        var horseA = Guid.NewGuid();
        var horseB = Guid.NewGuid();
        var standingA = new TournamentStanding(Guid.NewGuid(), tournamentId, horseA, null);
        standingA.Update(3, 1, null);
        var standingB = new TournamentStanding(Guid.NewGuid(), tournamentId, horseB, null);
        standingB.Update(3, 0, null);

        context.TournamentStandings.AddRange(standingA, standingB);
        await context.SaveChangesAsync();

        var queries = new ResultQueries(context);
        var rows = await queries.GetTournamentStandingsAsync(tournamentId);

        Assert.Equal(2, rows.Count);
        Assert.Equal(horseA, rows[0].HorseId); // higher Wins breaks the Points tie
        Assert.Equal(1, rows[0].Rank);
        Assert.Equal(horseB, rows[1].HorseId);
        Assert.Equal(2, rows[1].Rank);
    }

    [Fact]
    public async Task GetJockeyPerformanceAsync_NoResults_WinRateIsZero_NoDivideByZero()
    {
        await using var context = CreateContext();
        var queries = new ResultQueries(context);

        var dto = await queries.GetJockeyPerformanceAsync(Guid.NewGuid(), null);

        Assert.Equal(0, dto.TotalRaces);
        Assert.Equal(0d, dto.WinRate);
        Assert.Equal(0d, dto.AverageRank);
    }

    [Fact]
    public async Task GetJockeyPerformanceAsync_OnlyCountsPublishedResults()
    {
        await using var context = CreateContext();
        var tournamentId = Guid.NewGuid();
        var jockeyId = Guid.NewGuid();

        var race = Race.Create(tournamentId, Guid.NewGuid(), "R1", DateTime.UtcNow, null, 1000, 8, null);
        context.Races.Add(race);

        var entry = RaceEntry.Register(race.Id, Guid.NewGuid(), Guid.NewGuid());
        context.RaceEntries.Add(entry);

        var publishedResult = RaceResult.Create(race.Id, entry.Id, entry.HorseId, jockeyId);
        publishedResult.RecordFinish(1, 60000);
        publishedResult.Confirm(Guid.NewGuid());
        publishedResult.Publish();

        var entry2 = RaceEntry.Register(race.Id, Guid.NewGuid(), Guid.NewGuid());
        context.RaceEntries.Add(entry2);
        var pendingResult = RaceResult.Create(race.Id, entry2.Id, entry2.HorseId, jockeyId);
        pendingResult.RecordFinish(2, 61000); // never confirmed/published - must not count

        context.Set<RaceResult>().AddRange(publishedResult, pendingResult);
        await context.SaveChangesAsync();

        var queries = new ResultQueries(context);
        var dto = await queries.GetJockeyPerformanceAsync(jockeyId, null);

        Assert.Equal(1, dto.TotalRaces); // only the Published one
        Assert.Equal(1, dto.Wins);
        Assert.Equal(1d, dto.WinRate);
    }
}
