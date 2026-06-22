using FluentValidation;
using HRM.Assignment.Identity.Domain.Users.Enums;

namespace HRM.Assignment.Identity.Application.Features.Auth.Register;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    /// <summary>Roles a user is allowed to pick during self-registration (FR-01).</summary>
    private static readonly Role[] SelfServiceRoles =
    {
        Role.HorseOwner, Role.Jockey, Role.Spectator
    };

    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email là bắt buộc.")
            .MaximumLength(256)
            .EmailAddress().WithMessage("Email không hợp lệ.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Mật khẩu là bắt buộc.")
            .MinimumLength(6).WithMessage("Mật khẩu phải có ít nhất 6 ký tự.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Họ tên là bắt buộc.")
            .MaximumLength(200);

        RuleFor(x => x.Phone)
            .MaximumLength(20)
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.Roles)
            .NotEmpty().WithMessage("Phải chọn ít nhất một vai trò.")
            .Must(roles => roles is not null && roles.All(r => SelfServiceRoles.Contains(r)))
            .WithMessage("Chỉ được tự đăng ký vai trò Horse Owner, Jockey hoặc Spectator.");
    }
}
