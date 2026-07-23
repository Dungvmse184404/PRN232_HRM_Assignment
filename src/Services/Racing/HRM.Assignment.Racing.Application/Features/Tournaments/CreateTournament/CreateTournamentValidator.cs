using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.CreateTournament;

public sealed class CreateTournamentValidator : AbstractValidator<CreateTournamentCommand>
{
    public CreateTournamentValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200)
            .WithMessage("Tên giải đấu là bắt buộc (tối đa 200 ký tự).");
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
        RuleFor(x => x.MaxSlots).GreaterThan(0).When(x => x.MaxSlots.HasValue)
            .WithMessage("Số lượng slot tối đa phải lớn hơn 0.");
    }
}
