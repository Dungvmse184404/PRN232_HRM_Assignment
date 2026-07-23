using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.UpdateTournament;

public sealed class UpdateTournamentValidator : AbstractValidator<UpdateTournamentCommand>
{
    public UpdateTournamentValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
        RuleFor(x => x.MaxSlots).GreaterThan(0).When(x => x.MaxSlots.HasValue)
            .WithMessage("Số lượng slot tối đa phải lớn hơn 0.");
    }
}
