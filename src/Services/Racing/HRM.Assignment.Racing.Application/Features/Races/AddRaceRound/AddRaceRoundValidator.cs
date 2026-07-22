using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.Races.AddRaceRound;

public sealed class AddRaceRoundValidator : AbstractValidator<AddRaceRoundCommand>
{
    public AddRaceRoundValidator()
    {
        RuleFor(x => x.RaceId).NotEmpty();
        RuleFor(x => x.RoundNumber).GreaterThan(0);
        RuleFor(x => x.Name).MaximumLength(100);
    }
}
