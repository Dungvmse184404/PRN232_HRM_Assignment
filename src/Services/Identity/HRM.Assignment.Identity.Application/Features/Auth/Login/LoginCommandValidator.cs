using FluentValidation;

namespace HRM.Assignment.Identity.Application.Features.Auth.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Email là bắt buộc.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Mật khẩu là bắt buộc.");
    }
}
