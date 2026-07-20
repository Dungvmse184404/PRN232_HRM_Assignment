using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Features.Races.GetRaceLiveStatus;

/// <summary>FR-25 — read-only polling tối thiểu: trạng thái race + kết quả tạm/violation/report nếu có, không giả lập vị trí/telemetry.</summary>
public sealed record GetRaceLiveStatusQuery(Guid RaceId) : IQuery<RaceLiveStatusDto>;

internal sealed class GetRaceLiveStatusHandler(
    IRaceQueries races,
    IResultQueries results,
    IOfficiatingQueries officiating) : IQueryHandler<GetRaceLiveStatusQuery, RaceLiveStatusDto>
{
    public async Task<Result<RaceLiveStatusDto>> Handle(GetRaceLiveStatusQuery query, CancellationToken cancellationToken)
    {
        var race = await races.GetByIdAsync(query.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure<RaceLiveStatusDto>(RaceErrors.NotFound(query.RaceId));

        var raceResults = (await results.GetRaceResultsAsync(query.RaceId, cancellationToken)).ToList();
        var violations = (await officiating.GetViolationsByRaceAsync(query.RaceId, cancellationToken)).ToList();
        var report = await results.GetRaceReportAsync(query.RaceId, cancellationToken);

        // "Last activity" ở đây là suy ra từ dữ liệu thật (race/kết quả/violation/report) —
        // Race entity không có cột UpdatedAtUtc riêng nên không thể trả "last updated" của chính Race.
        var lastActivity = race.CreatedAtUtc;

        var latestConfirmed = raceResults
            .Where(r => r.ConfirmedAtUtc.HasValue)
            .Select(r => r.ConfirmedAtUtc!.Value)
            .DefaultIfEmpty(lastActivity)
            .Max();
        if (latestConfirmed > lastActivity) lastActivity = latestConfirmed;

        if (violations.Count > 0)
        {
            var latestViolation = violations.Max(v => v.RecordedAtUtc);
            if (latestViolation > lastActivity) lastActivity = latestViolation;
        }

        if (report is not null && report.CreatedAtUtc > lastActivity)
            lastActivity = report.CreatedAtUtc;

        return new RaceLiveStatusDto(
            race.Id, race.Status, race.StatusName, race.ScheduledStart, race.ScheduledEnd,
            lastActivity, raceResults.Count > 0, violations.Count, report is not null);
    }
}
