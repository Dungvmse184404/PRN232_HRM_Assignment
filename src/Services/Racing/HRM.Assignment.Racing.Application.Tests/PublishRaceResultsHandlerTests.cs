using HRM.Assignment.Racing.Application.Features.Results.PublishRaceResults;
using HRM.Assignment.Racing.Application.Tests.Fakes;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Results;
using Xunit;

namespace HRM.Assignment.Racing.Application.Tests;

public sealed class PublishRaceResultsHandlerTests
{
    private sealed record Fixture(
        PublishRaceResultsHandler Handler,
        FakeRaceRepository Races,
        FakeRaceEntryRepository Entries,
        FakeResultRepository Results,
        FakeUnitOfWork Uow,
        Race Race,
        RaceEntry Entry1, RaceEntry Entry2, RaceEntry Entry3,
        RaceResult Result1, RaceResult Result2, RaceResult Result3);

    private static Fixture CreateFixture(bool allConfirmed = true)
    {
        var races = new FakeRaceRepository();
        var entries = new FakeRaceEntryRepository();
        var results = new FakeResultRepository();
        var uow = new FakeUnitOfWork();
        var currentUser = new FakeCurrentUser(Guid.NewGuid(), "Admin");
        var handler = new PublishRaceResultsHandler(races, entries, results, currentUser, uow);

        var tournamentId = Guid.NewGuid();
        var race = Race.Create(tournamentId, Guid.NewGuid(), "Race 1", DateTime.UtcNow, null, 1000, 8, null);
        // State machine: Scheduled → RegistrationOpen → RegistrationClosed → Ongoing → Finished (C2 fix).
        race.ChangeStatus(RaceStatus.RegistrationOpen);
        race.ChangeStatus(RaceStatus.RegistrationClosed);
        race.ChangeStatus(RaceStatus.Ongoing);
        race.ChangeStatus(RaceStatus.Finished);
        races.Races.Add(race);

        var entry1 = RaceEntry.Register(race.Id, Guid.NewGuid(), Guid.NewGuid());
        entry1.ChangeStatus(EntryStatus.Confirmed);
        var entry2 = RaceEntry.Register(race.Id, Guid.NewGuid(), Guid.NewGuid());
        entry2.ChangeStatus(EntryStatus.Confirmed);
        var entry3 = RaceEntry.Register(race.Id, Guid.NewGuid(), Guid.NewGuid());
        entry3.ChangeStatus(EntryStatus.Confirmed);
        entries.Entries.AddRange(new[] { entry1, entry2, entry3 });

        var result1 = RaceResult.Create(race.Id, entry1.Id, entry1.HorseId, null);
        result1.RecordFinish(1, 60000);
        var result2 = RaceResult.Create(race.Id, entry2.Id, entry2.HorseId, null);
        result2.RecordFinish(2, 61000);
        var result3 = RaceResult.Create(race.Id, entry3.Id, entry3.HorseId, null);
        result3.RecordFinish(3, 62000);

        if (allConfirmed)
        {
            result1.Confirm(Guid.NewGuid());
            result2.Confirm(Guid.NewGuid());
            result3.Confirm(Guid.NewGuid());
        }

        results.Results.AddRange(new[] { result1, result2, result3 });

        return new Fixture(handler, races, entries, results, uow, race, entry1, entry2, entry3, result1, result2, result3);
    }

    [Fact]
    public async Task Handle_ResultsNotConfirmed_ReturnsFailure()
    {
        var f = CreateFixture(allConfirmed: false); // still Pending

        var command = new PublishRaceResultsCommand(f.Race.Id, null, new List<PublishPrizeItem>());
        var result = await f.Handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Result.NotConfirmed", result.Error.Code);
    }

    [Fact]
    public async Task Handle_ValidRequest_Succeeds_WithCorrectPointsAndPrizes()
    {
        var f = CreateFixture();
        var prizes = new List<PublishPrizeItem> { new(1, 5_000_000m), new(2, 3_000_000m), new(3, 1_000_000m) };
        var command = new PublishRaceResultsCommand(f.Race.Id, "Approved by admin", prizes);

        var result = await f.Handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.All(f.Results.Results, r => Assert.Equal(ResultStatus.Published, r.Status));

        var standingByHorse = f.Results.Standings.ToDictionary(s => s.HorseId!.Value);
        Assert.Equal(3, standingByHorse[f.Entry1.HorseId].Points); // rank 1 -> 3 points
        Assert.Equal(1, standingByHorse[f.Entry1.HorseId].Wins);
        Assert.Equal(2, standingByHorse[f.Entry2.HorseId].Points); // rank 2 -> 2 points
        Assert.Equal(1, standingByHorse[f.Entry3.HorseId].Points); // rank 3 -> 1 point

        Assert.Equal(3, f.Results.Prizes.Count);
        Assert.Contains(f.Results.Prizes, p => p.Rank == 1 && p.Amount == 5_000_000m);
        Assert.Contains(f.Results.Prizes, p => p.Rank == 3 && p.Amount == 1_000_000m);
    }

    [Fact]
    public async Task Handle_RankWithoutPrizeInRequest_NoPrizeRowCreated()
    {
        var f = CreateFixture();
        // Only rank 1 gets a prize — ranks 2 and 3 receive none (queried as 0, per design).
        var command = new PublishRaceResultsCommand(f.Race.Id, null, new List<PublishPrizeItem> { new(1, 5_000_000m) });

        var result = await f.Handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Single(f.Results.Prizes);
        Assert.DoesNotContain(f.Results.Prizes, p => p.Rank == 2);
        Assert.DoesNotContain(f.Results.Prizes, p => p.Rank == 3);
    }

    [Fact]
    public async Task Handle_PublishedTwice_SecondCallRejected_NoDoubleStandingOrPrizeOrEvent()
    {
        var f = CreateFixture();
        var command = new PublishRaceResultsCommand(f.Race.Id, null, new List<PublishPrizeItem> { new(1, 5_000_000m) });

        var first = await f.Handler.Handle(command, CancellationToken.None);
        Assert.True(first.IsSuccess);

        var pointsAfterFirst = f.Results.Standings.Sum(s => s.Points);
        var prizeCountAfterFirst = f.Results.Prizes.Count;
        var domainEventCountAfterFirst = f.Race.DomainEvents.Count;

        var second = await f.Handler.Handle(command, CancellationToken.None);

        Assert.True(second.IsFailure);
        Assert.Equal("Result.AlreadyPublished", second.Error.Code);
        Assert.Equal(pointsAfterFirst, f.Results.Standings.Sum(s => s.Points)); // not doubled
        Assert.Equal(prizeCountAfterFirst, f.Results.Prizes.Count); // no duplicate prize
        Assert.Equal(1, domainEventCountAfterFirst); // event only ever raised once
        Assert.Equal(domainEventCountAfterFirst, f.Race.DomainEvents.Count); // still just once after the rejected retry
    }

    [Fact]
    public async Task Handle_InvalidRank_ReturnsFailure()
    {
        var f = CreateFixture();
        var command = new PublishRaceResultsCommand(f.Race.Id, null, new List<PublishPrizeItem> { new(99, 1_000m) });

        var result = await f.Handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Prize.InvalidAmount", result.Error.Code);
    }
}
