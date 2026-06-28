using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.Officiating.AssignReferee;

public sealed class AssignRefereeValidator : AbstractValidator<AssignRefereeCommand>
{
    public AssignRefereeValidator()
    {
        RuleFor(x => x.RaceId).NotEmpty().WithMessage("RaceId là b?t bu?c.");
        RuleFor(x => x.RefereeUserId).NotEmpty().WithMessage("RefereeUserId là b?t bu?c.");
    }
}
