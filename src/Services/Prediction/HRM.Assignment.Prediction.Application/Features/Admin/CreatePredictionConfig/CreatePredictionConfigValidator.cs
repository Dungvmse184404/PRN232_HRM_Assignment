using FluentValidation;

namespace HRM.Assignment.Prediction.Application.Features.Admin.CreatePredictionConfig;

public sealed class CreatePredictionConfigValidator : AbstractValidator<CreatePredictionConfigCommand>
{
    public CreatePredictionConfigValidator()
    {
        RuleFor(x => x.RaceId).NotEmpty();
        RuleFor(x => x.Rules).MaximumLength(1000);
        RuleFor(x => x.RewardValue).GreaterThanOrEqualTo(0).When(x => x.RewardValue.HasValue);
        RuleFor(x => x.MinStake).GreaterThan(0).When(x => x.MinStake.HasValue);
        RuleFor(x => x.MaxStake).GreaterThan(0).When(x => x.MaxStake.HasValue);
        RuleFor(x => x.MaxStake)
            .GreaterThanOrEqualTo(x => x.MinStake!.Value)
            .When(x => x.MinStake.HasValue && x.MaxStake.HasValue)
            .WithMessage("MaxStake phải >= MinStake.");
        RuleFor(x => x.HouseCutPercent).InclusiveBetween(0m, 1m)
            .When(x => x.HouseCutPercent.HasValue)
            .WithMessage("HouseCutPercent phải trong khoảng 0 đến 1 (vd 0.10 = 10%). Để trống = mặc định 7%.");
    }
}
