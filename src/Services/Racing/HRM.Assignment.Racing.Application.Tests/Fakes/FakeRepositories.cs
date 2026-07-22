using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Officiating;
using HRM.Assignment.Racing.Domain.Prizes;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Results;
using HRM.Assignment.Racing.Domain.Tournaments;

namespace HRM.Assignment.Racing.Application.Tests.Fakes;

internal sealed class FakeRaceRepository : IRaceRepository
{
    public readonly List<Race> Races = new();

    public Task<Race?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Races.FirstOrDefault(r => r.Id == id));

    public Task<bool> IsOverlappingAsync(Guid trackId, DateTime scheduledStart, DateTime? scheduledEnd, Guid? excludeRaceId = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(false);

    public Task<int> CountEntriesAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        Task.FromResult(0);

    public void Add(Race race) => Races.Add(race);
}

internal sealed class FakeRaceEntryRepository : IRaceEntryRepository
{
    public readonly List<RaceEntry> Entries = new();

    public Task<RaceEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Entries.FirstOrDefault(e => e.Id == id && e.IsActive));

    public Task<RaceEntry?> GetByRaceAndHorseAsync(Guid raceId, Guid horseId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Entries.FirstOrDefault(e => e.RaceId == raceId && e.HorseId == horseId && e.IsActive));

    public Task<bool> ExistsAsync(Guid raceId, Guid horseId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Entries.Any(e => e.RaceId == raceId && e.HorseId == horseId && e.IsActive));

    public Task<List<RaceEntry>> GetByRaceIdAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Entries.Where(e => e.RaceId == raceId && e.IsActive).ToList());

    public void Add(RaceEntry entry) => Entries.Add(entry);
}

internal sealed class FakeOfficiatingRepository : IOfficiatingRepository
{
    public readonly List<RefereeAssignment> Assignments = new();
    public readonly List<HorseInspection> Inspections = new();
    public readonly List<Violation> Violations = new();

    public Task<RefereeAssignment?> GetAssignmentAsync(Guid raceId, Guid refereeUserId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Assignments.FirstOrDefault(a => a.RaceId == raceId && a.RefereeUserId == refereeUserId));

    public Task<bool> ExistsAssignmentAsync(Guid raceId, Guid refereeUserId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Assignments.Any(a => a.RaceId == raceId && a.RefereeUserId == refereeUserId));

    public Task<Guid> GetRaceIdByEntryAsync(Guid raceEntryId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Guid.Empty);

    public void AddAssignment(RefereeAssignment assignment) => Assignments.Add(assignment);
    public void AddInspection(HorseInspection inspection) => Inspections.Add(inspection);
    public void AddViolation(Violation violation) => Violations.Add(violation);
}

internal sealed class FakeResultRepository : IResultRepository
{
    public readonly List<RaceResult> Results = new();
    public readonly List<RaceReport> Reports = new();
    public readonly List<TournamentStanding> Standings = new();
    public readonly List<Prize> Prizes = new();

    public Task<RaceResult?> GetRaceResultAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Results.FirstOrDefault(r => r.Id == id));

    public Task<IEnumerable<RaceResult>> GetRaceResultsByRaceAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Results.Where(r => r.RaceId == raceId).AsEnumerable());

    public Task<bool> HasResultsAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Results.Any(r => r.RaceId == raceId));

    public void AddRaceResult(RaceResult result) => Results.Add(result);
    public void AddRaceReport(RaceReport report) => Reports.Add(report);

    public Task<List<TournamentStanding>> GetStandingsByTournamentAsync(Guid tournamentId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Standings.Where(s => s.TournamentId == tournamentId).ToList());

    public void AddStanding(TournamentStanding standing) => Standings.Add(standing);
    public void AddPrize(Prize price) => Prizes.Add(price);
}
