using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Domain.Forecasts;

namespace HRM.Assignment.Prediction.Application.Features.Forecasts.GetRaceForecast;

/// <summary>
/// Read the latest stored AI forecast for a race. Any logged-in role may view win probabilities;
/// <paramref name="IncludeOdds"/> (Admin only) also returns the suggested odds - AI forecast stays
/// separate from the betting feature.
/// </summary>
public sealed record GetRaceForecastQuery(Guid RaceId, bool IncludeOdds = false) : IQuery<RaceForecastDto>;

internal sealed class GetRaceForecastHandler(IRaceForecastRepository forecasts)
    : IQueryHandler<GetRaceForecastQuery, RaceForecastDto>
{
    public async Task<Result<RaceForecastDto>> Handle(
        GetRaceForecastQuery query, CancellationToken cancellationToken)
    {
        var forecast = await forecasts.GetLatestByRaceIdAsync(query.RaceId, cancellationToken);
        if (forecast is null || forecast.Status != Domain.Forecasts.Enums.ForecastStatus.Published)
            return Result.Failure<RaceForecastDto>(ForecastErrors.NotFound(query.RaceId));

        return Result.Success(ForecastMapper.ToDto(forecast, query.IncludeOdds));
    }
}
