using FluentValidation;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Horse.Application.Common;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Application.Common.Messaging;
using HRM.Assignment.Horse.Application.Common.Models;
using HRM.Assignment.Horse.Domain.Horses;

namespace HRM.Assignment.Horse.Application.Features.Horses.AddDocument;

/// <summary>Attaches a document (pedigree, vaccination…) to a horse (FR-08).</summary>
public sealed record AddHorseDocumentCommand(Guid HorseId, string DocType, string FileUrl)
    : ICommand<HorseDocumentDto>;

public sealed class AddHorseDocumentValidator : AbstractValidator<AddHorseDocumentCommand>
{
    public AddHorseDocumentValidator()
    {
        RuleFor(x => x.DocType).NotEmpty().WithMessage("Loại giấy tờ là bắt buộc.").MaximumLength(50);
        RuleFor(x => x.FileUrl).NotEmpty().WithMessage("Đường dẫn file là bắt buộc.").MaximumLength(500);
    }
}

internal sealed class AddHorseDocumentHandler(
    IHorseRepository horses,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<AddHorseDocumentCommand, HorseDocumentDto>
{
    public async Task<Result<HorseDocumentDto>> Handle(AddHorseDocumentCommand command, CancellationToken cancellationToken)
    {
        var loaded = await HorseAccess.LoadOwnedAsync(horses, currentUser, command.HorseId, cancellationToken);
        if (loaded.IsFailure)
            return Result.Failure<HorseDocumentDto>(loaded.Error);

        var document = loaded.Value.AddDocument(command.DocType.Trim(), command.FileUrl.Trim());
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return HorseDocumentDto.FromDocument(document);
    }
}
