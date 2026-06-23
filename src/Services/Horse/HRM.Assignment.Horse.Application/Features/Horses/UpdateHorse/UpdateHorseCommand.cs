using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Horse.Application.Common;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Application.Common.Messaging;
using HRM.Assignment.Horse.Application.Common.Models;
using HRM.Assignment.Horse.Domain.Horses;
using HRM.Assignment.Horse.Domain.Horses.Enums;

namespace HRM.Assignment.Horse.Application.Features.Horses.UpdateHorse;

/// <summary>Updates an owned horse's editable fields (FR-07).</summary>
public sealed record UpdateHorseCommand(
    Guid HorseId,
    string Name,
    HorseGender Gender,
    DateOnly? DateOfBirth,
    string? Breed,
    string? Color,
    decimal? WeightKg,
    decimal? HeightCm) : ICommand<HorseDto>;

internal sealed class UpdateHorseHandler(
    IHorseRepository horses,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateHorseCommand, HorseDto>
{
    public async Task<Result<HorseDto>> Handle(UpdateHorseCommand command, CancellationToken cancellationToken)
    {
        var loaded = await HorseAccess.LoadOwnedAsync(horses, currentUser, command.HorseId, cancellationToken);
        if (loaded.IsFailure)
            return Result.Failure<HorseDto>(loaded.Error);

        var horse = loaded.Value;
        horse.UpdateDetails(
            command.Name.Trim(),
            command.Gender,
            command.DateOfBirth,
            string.IsNullOrWhiteSpace(command.Breed) ? null : command.Breed.Trim(),
            string.IsNullOrWhiteSpace(command.Color) ? null : command.Color.Trim(),
            command.WeightKg,
            command.HeightCm);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return HorseDto.FromHorse(horse);
    }
}
