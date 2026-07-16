using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Tests.Fakes;

internal sealed class FakeResultQueries : IResultQueries
{
    public RaceResultsSummaryDto? RaceResultsSummary;
    public HorseResultsDto? HorseResults;
    public JockeyPerformanceDto? JockeyPerformance;
    public Guid? LastRequestedJockeyId;
    public bool LastIncludeUnpublished;

    public Task<IEnumerable<RaceResultDto>> GetRaceResultsAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Enumerable.Empty<RaceResultDto>());

    public Task<RaceReportDto?> GetRaceReportAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        Task.FromResult<RaceReportDto?>(null);

    public Task<RaceResultsSummaryDto?> GetRaceResultsSummaryAsync(Guid raceId, bool includeUnpublished, CancellationToken cancellationToken = default)
    {
        LastIncludeUnpublished = includeUnpublished;
        return Task.FromResult(RaceResultsSummary);
    }

    public Task<List<TournamentStandingRowDto>> GetTournamentStandingsAsync(Guid tournamentId, CancellationToken cancellationToken = default) =>
        Task.FromResult(new List<TournamentStandingRowDto>());

    public Task<HorseResultsDto> GetHorseResultsAsync(Guid horseId, Guid? tournamentId, int pageNumber, int pageSize, CancellationToken cancellationToken = default) =>
        Task.FromResult(HorseResults!);

    public Task<JockeyPerformanceDto> GetJockeyPerformanceAsync(Guid jockeyId, Guid? tournamentId, CancellationToken cancellationToken = default)
    {
        LastRequestedJockeyId = jockeyId;
        return Task.FromResult(JockeyPerformance!);
    }
}

internal sealed class FakeRaceEntryQueries : IRaceEntryQueries
{
    public int OwnedEntryCount;

    public Task<PagedResult<RaceEntryDto>> GetEntriesAsync(
        Guid? raceId, Guid? horseId, Guid? ownerUserId, Guid? jockeyId, EntryStatus? status,
        int pageNumber, int pageSize, CancellationToken cancellationToken = default) =>
        Task.FromResult(PagedResult<RaceEntryDto>.Create(Array.Empty<RaceEntryDto>(), pageNumber, pageSize, OwnedEntryCount));

    public Task<RaceEntryDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult<RaceEntryDto?>(null);
}

internal sealed class FakeJockeyQueries : IJockeyQueries
{
    public JockeyDto? JockeyForUser;

    public Task<PagedResult<JockeyDto>> GetJockeysAsync(
        string? search, JockeyStatus? status, int pageNumber, int pageSize, CancellationToken cancellationToken = default) =>
        Task.FromResult(PagedResult<JockeyDto>.Create(Array.Empty<JockeyDto>(), pageNumber, pageSize, 0));

    public Task<JockeyDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult<JockeyDto?>(null);

    public Task<JockeyDto?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Task.FromResult(JockeyForUser is not null && JockeyForUser.UserId == userId ? JockeyForUser : null);
}
