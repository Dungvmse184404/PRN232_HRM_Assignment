using FluentValidation;

namespace HRM.Assignment.Prediction.Application.Features.Forecasts.GenerateRaceForecast;

public sealed class GenerateRaceForecastValidator : AbstractValidator<GenerateRaceForecastCommand>
{
    public GenerateRaceForecastValidator()
    {
        RuleFor(x => x.RaceId).NotEmpty();
    }
}
