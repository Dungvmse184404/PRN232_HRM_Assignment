using FluentValidation;

namespace HRM.Assignment.Racing.Application.Features.Tracks.UpdateTrack;

public sealed class UpdateTrackValidator : AbstractValidator<UpdateTrackCommand>
{
    public UpdateTrackValidator()
    {
        RuleFor(x => x.TrackId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LengthM).GreaterThan(0).WithMessage("Chiều dài đường đua phải lớn hơn 0.");
    }
}
