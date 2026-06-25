using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.Races.CreateRace;

public sealed class CreateRaceValidator : AbstractValidator<CreateRaceCommand>
{
    public CreateRaceValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DistanceM).GreaterThan(0);
        RuleFor(x => x.MaxHorses).InclusiveBetween(2, 20);
        RuleFor(x => x.ScheduledStart).NotEmpty();
        RuleForEach(x => x.Rounds).ChildRules(r =>
        {
            r.RuleFor(x => x.RoundNumber).GreaterThan(0);
        });
    }
}
