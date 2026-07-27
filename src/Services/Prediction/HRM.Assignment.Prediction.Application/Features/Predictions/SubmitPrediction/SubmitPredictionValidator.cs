using FluentValidation;

namespace HRM.Assignment.Prediction.Application.Features.Predictions.SubmitPrediction;

public sealed class SubmitPredictionValidator : AbstractValidator<SubmitPredictionCommand>
{
    public SubmitPredictionValidator()
    {
        RuleFor(x => x.RaceId).NotEmpty();
        RuleFor(x => x.PredictedWinnerHorseId).NotEmpty();
        RuleFor(x => x.StakeAmount).GreaterThan(0).WithMessage("Số điểm dự đoán phải lớn hơn 0.");
    }
}
