using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.Officiating.CreateInspection;

public sealed class CreateInspectionValidator : AbstractValidator<CreateInspectionCommand>
{
    public CreateInspectionValidator()
    {
        RuleFor(x => x.RaceEntryId).NotEmpty().WithMessage("RaceEntryId là bắt buộc.");
        RuleFor(x => x.Result).IsInEnum().WithMessage("Result không hợp lệ.");
    }
}
