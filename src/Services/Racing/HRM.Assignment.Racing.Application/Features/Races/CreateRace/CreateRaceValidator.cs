using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.Races.CreateRace;

public sealed class CreateRaceValidator : AbstractValidator<CreateRaceCommand>
{
    public CreateRaceValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DistanceM).GreaterThan(0);
        RuleFor(x => x.MaxHorses).InclusiveBetween(2, 20);
        RuleFor(x => x.ScheduledStart).NotEmpty();

        // M5 fix: validate thời gian cuộc đua hợp lệ
        RuleFor(x => x.ScheduledEnd)
            .GreaterThan(x => x.ScheduledStart)
            .When(x => x.ScheduledEnd.HasValue)
            .WithMessage("Thời gian kết thúc cuộc đua phải sau thời gian bắt đầu.");

        RuleFor(x => x.RegistrationDeadline)
            .LessThan(x => x.ScheduledStart)
            .When(x => x.RegistrationDeadline.HasValue)
            .WithMessage("Hạn đăng ký phải trước thời gian bắt đầu cuộc đua.");

        RuleForEach(x => x.Rounds).ChildRules(r =>
        {
            r.RuleFor(x => x.RoundNumber).GreaterThan(0);
        });
    }
}
