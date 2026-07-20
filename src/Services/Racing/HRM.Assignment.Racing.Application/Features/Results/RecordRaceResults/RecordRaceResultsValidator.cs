using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.Results.RecordRaceResults;

public sealed class RecordRaceResultsValidator : AbstractValidator<RecordRaceResultsCommand>
{
    public RecordRaceResultsValidator()
    {
        RuleFor(x => x.RaceId).NotEmpty();

        RuleFor(x => x.Results)
            .NotEmpty().WithMessage("Phải có ít nhất một kết quả.");

        RuleForEach(x => x.Results).ChildRules(item =>
        {
            item.RuleFor(x => x.RaceEntryId).NotEmpty();
            item.RuleFor(x => x.FinishPosition).GreaterThan(0);
            item.RuleFor(x => x.FinishTimeMs).GreaterThan(0)
                .When(x => x.FinishTimeMs.HasValue);
        });

        // Không cho 2 ngựa cùng một vị trí về đích.
        RuleFor(x => x.Results)
            .Must(list => list.Select(i => i.FinishPosition).Distinct().Count() == list.Count)
            .WithMessage("Vị trí về đích không được trùng nhau.");

        // Không cho một lượt đăng ký xuất hiện nhiều lần trong cùng một lần nhập.
        RuleFor(x => x.Results)
            .Must(list => list.Select(i => i.RaceEntryId).Distinct().Count() == list.Count)
            .WithMessage("Một lượt đăng ký không được xuất hiện nhiều lần.");
    }
}