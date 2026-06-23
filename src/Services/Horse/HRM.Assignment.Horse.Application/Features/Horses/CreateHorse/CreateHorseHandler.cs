using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Application.Common.Messaging;
using HRM.Assignment.Horse.Application.Common.Models;
using HRM.Assignment.Horse.Domain.Horses;

namespace HRM.Assignment.Horse.Application.Features.Horses.CreateHorse;

internal sealed class CreateHorseHandler(
    IHorseRepository horses,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateHorseCommand, HorseDto>
{
    public async Task<Result<HorseDto>> Handle(CreateHorseCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } ownerUserId)
            return Result.Failure<HorseDto>(Error.Unauthorized("Cần đăng nhập để tạo ngựa."));

        var horse = Domain.Horses.Horse.Register(
            ownerUserId,
            command.Name.Trim(),
            command.Gender,
            command.DateOfBirth,
            string.IsNullOrWhiteSpace(command.Breed) ? null : command.Breed.Trim(),
            string.IsNullOrWhiteSpace(command.Color) ? null : command.Color.Trim(),
            command.WeightKg,
            command.HeightCm);

        horses.Add(horse);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return HorseDto.FromHorse(horse);
    }
}
