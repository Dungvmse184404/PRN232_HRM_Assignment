using FluentValidation;

namespace HRM.Assignment.Horse.Application.Features.Horses.CreateHorse;

public sealed class CreateHorseValidator : AbstractValidator<CreateHorseCommand>
{
    public CreateHorseValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên ngựa là bắt buộc.")
            .MaximumLength(100);

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Giới tính không hợp lệ.");

        RuleFor(x => x.Breed).MaximumLength(100);
        RuleFor(x => x.Color).MaximumLength(50);

        RuleFor(x => x.WeightKg)
            .GreaterThan(0).When(x => x.WeightKg.HasValue)
            .WithMessage("Cân nặng phải lớn hơn 0.");

        RuleFor(x => x.HeightCm)
            .GreaterThan(0).When(x => x.HeightCm.HasValue)
            .WithMessage("Chiều cao phải lớn hơn 0.");

        RuleFor(x => x.DateOfBirth)
            .Must(d => d!.Value <= DateOnly.FromDateTime(DateTime.UtcNow))
            .When(x => x.DateOfBirth.HasValue)
            .WithMessage("Ngày sinh không thể ở tương lai.");
    }
}
