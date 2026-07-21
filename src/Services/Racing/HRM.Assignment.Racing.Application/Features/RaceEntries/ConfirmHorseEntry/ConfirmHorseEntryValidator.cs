using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.ConfirmHorseEntry;

public sealed class ConfirmHorseEntryValidator : AbstractValidator<ConfirmHorseEntryCommand>
{
    public ConfirmHorseEntryValidator()
    {
        RuleFor(x => x.EntryId).NotEmpty();
    }
}
