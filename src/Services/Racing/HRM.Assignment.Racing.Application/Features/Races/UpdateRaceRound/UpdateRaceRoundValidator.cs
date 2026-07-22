using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.Races.UpdateRaceRound;

public sealed class UpdateRaceRoundValidator : AbstractValidator<UpdateRaceRoundCommand>
{
    public UpdateRaceRoundValidator()
    {
        RuleFor(x => x.RaceId).NotEmpty();
        RuleFor(x => x.RoundId).NotEmpty();
        RuleFor(x => x.RoundNumber).GreaterThan(0);
        RuleFor(x => x.Name).MaximumLength(100);
    }
}
