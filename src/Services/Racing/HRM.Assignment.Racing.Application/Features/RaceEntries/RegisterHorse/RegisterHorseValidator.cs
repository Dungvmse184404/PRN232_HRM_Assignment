using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.RegisterHorse;

public sealed class RegisterHorseValidator : AbstractValidator<RegisterHorseCommand>
{
    public RegisterHorseValidator()
    {
        RuleFor(x => x.RaceId).NotEmpty();
        RuleFor(x => x.HorseId).NotEmpty();
    }
}
