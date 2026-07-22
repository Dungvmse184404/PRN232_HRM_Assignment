using FluentValidation;

namespace HRM.Assignment.Prediction.Application.Features.Admin.GradeRacePredictions;

public sealed class GradeRacePredictionsValidator : AbstractValidator<GradeRacePredictionsCommand>
{
    public GradeRacePredictionsValidator()
    {
        RuleFor(x => x.RaceId).NotEmpty();
        RuleFor(x => x.WinningHorseId).NotEmpty();
    }
}
