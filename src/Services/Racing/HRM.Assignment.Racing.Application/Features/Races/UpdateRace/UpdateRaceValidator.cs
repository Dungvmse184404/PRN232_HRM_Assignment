using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.Races.UpdateRace;

public sealed class UpdateRaceValidator : AbstractValidator<UpdateRaceCommand>
{
    public UpdateRaceValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DistanceM).GreaterThan(0);
        RuleFor(x => x.MaxHorses).InclusiveBetween(2, 20);
    }
}
