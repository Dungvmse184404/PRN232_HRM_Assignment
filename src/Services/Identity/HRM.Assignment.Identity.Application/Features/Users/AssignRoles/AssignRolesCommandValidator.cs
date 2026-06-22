using FluentValidation;
using HRM.Assignment.Identity.Domain.Users.Enums;

namespace HRM.Assignment.Identity.Application.Features.Users.AssignRoles;

public sealed class AssignRolesCommandValidator : AbstractValidator<AssignRolesCommand>
{
    public AssignRolesCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();

        RuleFor(x => x.Roles)
            .NotEmpty().WithMessage("Phải chọn ít nhất một vai trò.")
            .Must(roles => roles is not null && roles.All(r => r != Role.None))
            .WithMessage("Vai trò không hợp lệ.");
    }
}
