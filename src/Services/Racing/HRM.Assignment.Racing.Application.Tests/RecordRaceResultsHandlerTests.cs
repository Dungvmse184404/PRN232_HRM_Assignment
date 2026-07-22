using HRM.Assignment.Racing.Application.Features.Results.RecordRaceResults;
using HRM.Assignment.Racing.Application.Tests.Fakes;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Officiating;
using HRM.Assignment.Racing.Domain.Races;
using Xunit;

namespace HRM.Assignment.Racing.Application.Tests;

public sealed class RecordRaceResultsHandlerTests
{
    private static (RecordRaceResultsHandler handler, FakeRaceRepository races, FakeRaceEntryRepository entries,
        FakeOfficiatingRepository officiating, FakeResultRepository results, FakeUnitOfWork uow, Guid refereeId) CreateSut()
    {
        var races = new FakeRaceRepository();
        var entries = new FakeRaceEntryRepository();
        var officiating = new FakeOfficiatingRepository();
        var results = new FakeResultRepository();
        var uow = new FakeUnitOfWork();
        var refereeId = Guid.NewGuid();
        var currentUser = new FakeCurrentUser(refereeId);

        var handler = new RecordRaceResultsHandler(races, entries, officiating, results, currentUser, uow);
        return (handler, races, entries, officiating, results, uow, refereeId);
    }

    private static Race CreateFinishedRace(FakeRaceRepository repo, Guid tournamentId, Guid trackId)
    {
        var race = Race.Create(tournamentId, trackId, "Race 1", DateTime.UtcNow, null, 1000, 8, null);
        // State machine: Scheduled → RegistrationOpen → RegistrationClosed → Ongoing → Finished.
        // (Domain invariant được thêm ở C2 fix — test phải đi qua đúng lifecycle.)
        race.ChangeStatus(RaceStatus.RegistrationOpen);
        race.ChangeStatus(RaceStatus.RegistrationClosed);
        race.ChangeStatus(RaceStatus.Ongoing);
        race.ChangeStatus(RaceStatus.Finished);
        repo.Races.Add(race);
        return race;
    }

    private static RaceEntry CreateConfirmedEntry(FakeRaceEntryRepository repo, Guid raceId)
    {
        var entry = RaceEntry.Register(raceId, Guid.NewGuid(), Guid.NewGuid());
        entry.ChangeStatus(EntryStatus.Confirmed);
        repo.Entries.Add(entry);
        return entry;
    }

    [Fact]
    public async Task Handle_RaceNotFinished_ReturnsFailure()
    {
        var (handler, races, entries, officiating, results, _, refereeId) = CreateSut();
        var race = Race.Create(Guid.NewGuid(), Guid.NewGuid(), "Race 1", DateTime.UtcNow, null, 1000, 8, null);
        races.Races.Add(race); // Status stays Scheduled — not Finished.
        officiating.Assignments.Add(RefereeAssignment.Create(race.Id, refereeId, Guid.NewGuid()));

        var command = new RecordRaceResultsCommand(race.Id, new List<RecordRaceResultItem>());
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Race.NotFinished", result.Error.Code);
    }

    [Fact]
    public async Task Handle_RefereeNotAssigned_ReturnsFailure()
    {
        var (handler, races, entries, officiating, results, _, refereeId) = CreateSut();
        var race = CreateFinishedRace(races, Guid.NewGuid(), Guid.NewGuid());
        // No RefereeAssignment added — referee is not assigned to this race.

        var command = new RecordRaceResultsCommand(race.Id, new List<RecordRaceResultItem>());
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Referee.Forbidden", result.Error.Code);
    }

    [Fact]
    public async Task Handle_MissingConfirmedEntry_ReturnsFailure()
    {
        var (handler, races, entries, officiating, results, _, refereeId) = CreateSut();
        var race = CreateFinishedRace(races, Guid.NewGuid(), Guid.NewGuid());
        officiating.Assignments.Add(RefereeAssignment.Create(race.Id, refereeId, Guid.NewGuid()));
        var entry = CreateConfirmedEntry(entries, race.Id);
        var otherEntry = CreateConfirmedEntry(entries, race.Id); // Second confirmed entry left out of the request.

        var command = new RecordRaceResultsCommand(race.Id, new List<RecordRaceResultItem>
        {
            new(entry.Id, 1, 60000)
        });
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Result.IncompleteEntries", result.Error.Code);
    }

    [Fact]
    public async Task Handle_ValidRequest_Succeeds()
    {
        var (handler, races, entries, officiating, results, uow, refereeId) = CreateSut();
        var race = CreateFinishedRace(races, Guid.NewGuid(), Guid.NewGuid());
        officiating.Assignments.Add(RefereeAssignment.Create(race.Id, refereeId, Guid.NewGuid()));
        var entry1 = CreateConfirmedEntry(entries, race.Id);
        var entry2 = CreateConfirmedEntry(entries, race.Id);

        var command = new RecordRaceResultsCommand(race.Id, new List<RecordRaceResultItem>
        {
            new(entry1.Id, 1, 60000),
            new(entry2.Id, 2, 61000)
        });
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, results.Results.Count);
        Assert.Equal(1, uow.SaveChangesCallCount);
    }

    [Fact]
    public async Task Handle_RecordedTwice_SecondCallRejected()
    {
        var (handler, races, entries, officiating, results, _, refereeId) = CreateSut();
        var race = CreateFinishedRace(races, Guid.NewGuid(), Guid.NewGuid());
        officiating.Assignments.Add(RefereeAssignment.Create(race.Id, refereeId, Guid.NewGuid()));
        var entry = CreateConfirmedEntry(entries, race.Id);

        var command = new RecordRaceResultsCommand(race.Id, new List<RecordRaceResultItem> { new(entry.Id, 1, 60000) });
        var first = await handler.Handle(command, CancellationToken.None);
        Assert.True(first.IsSuccess);

        var second = await handler.Handle(command, CancellationToken.None);
        Assert.True(second.IsFailure);
        Assert.Equal("Result.Conflict", second.Error.Code);
        Assert.Single(results.Results); // no duplicate row was added
    }
}
