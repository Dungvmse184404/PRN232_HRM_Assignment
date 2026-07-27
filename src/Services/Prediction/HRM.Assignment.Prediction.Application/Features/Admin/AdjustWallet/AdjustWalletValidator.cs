using FluentValidation;

namespace HRM.Assignment.Prediction.Application.Features.Admin.AdjustWallet;

public sealed class AdjustWalletValidator : AbstractValidator<AdjustWalletCommand>
{
    public AdjustWalletValidator()
    {
        RuleFor(x => x.SpectatorUserId).NotEmpty();
        RuleFor(x => x.Amount).NotEqual(0m).WithMessage("Số điểm điều chỉnh không được bằng 0.");
        RuleFor(x => x.Note).MaximumLength(500);
    }
}
