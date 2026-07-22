using FluentValidation;

namespace HRM.Assignment.Prediction.Application.Features.Admin.CreatePredictionConfig;

public sealed class CreatePredictionConfigValidator : AbstractValidator<CreatePredictionConfigCommand>
{
    public CreatePredictionConfigValidator()
    {
        RuleFor(x => x.RaceId).NotEmpty();
        RuleFor(x => x.Rules).MaximumLength(1000);
        RuleFor(x => x.RewardValue).GreaterThanOrEqualTo(0).When(x => x.RewardValue.HasValue);
    }
}
