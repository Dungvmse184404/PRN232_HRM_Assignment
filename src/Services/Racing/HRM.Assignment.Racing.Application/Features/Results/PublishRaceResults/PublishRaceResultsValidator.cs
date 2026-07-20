using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.Results.PublishRaceResults;

public sealed class PublishRaceResultsValidator : AbstractValidator<PublishRaceResultsCommand>
{
    public PublishRaceResultsValidator()
    {
        RuleFor(x => x.RaceId).NotEmpty();
        RuleFor(x => x.Prizes).NotNull();

        RuleForEach(x => x.Prizes).ChildRules(item =>
        {
            item.RuleFor(x => x.Rank).GreaterThan(0);
            item.RuleFor(x => x.Amount).GreaterThanOrEqualTo(0);
        });

        RuleFor(x => x.Prizes)
            .Must(list => list.Select(p => p.Rank).Distinct().Count() == list.Count)
            .WithMessage("Không được trùng hạng (rank) trong danh sách tiền thưởng.")
            .When(x => x.Prizes is not null);
    }
}
