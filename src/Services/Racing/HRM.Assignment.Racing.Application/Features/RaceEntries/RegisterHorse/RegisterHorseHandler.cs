using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.RegisterHorse;

internal sealed class RegisterHorseHandler(
    IRaceRepository races,
    IRaceEntryRepository entries,
    ICurrentUser currentUser,
    IHorseLookupClient horseLookup,
    IUnitOfWork unitOfWork) : ICommandHandler<RegisterHorseCommand, RaceEntryDto>
{
    public async Task<Result<RaceEntryDto>> Handle(RegisterHorseCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } ownerUserId)
            return Result.Failure<RaceEntryDto>(Error.Unauthorized("Cần đăng nhập để đăng ký ngựa."));

        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure<RaceEntryDto>(RaceErrors.NotFound(command.RaceId));

        // C3 fix: chỉ cho đăng ký khi race đang mở đăng ký (RegistrationOpen).
        // Trước đây cho phép cả Scheduled (mới tạo, chưa mở đăng ký) -> owner bypass registration window.
        if (race.Status != RaceStatus.RegistrationOpen)
            return Result.Failure<RaceEntryDto>(RaceErrors.NotScheduled);

        if (race.RegistrationDeadline.HasValue && DateTime.UtcNow > race.RegistrationDeadline.Value)
            return Result.Failure<RaceEntryDto>(RaceErrors.RegistrationClosed);

        if (await entries.ExistsAsync(command.RaceId, command.HorseId, cancellationToken))
            return Result.Failure<RaceEntryDto>(RaceEntryErrors.AlreadyRegistered);

        // Check max_horses (FR-13 TC02)
        var existingEntries = await entries.GetByRaceIdAsync(command.RaceId, cancellationToken);
        if (existingEntries.Count >= race.MaxHorses)
            return Result.Failure<RaceEntryDto>(RaceErrors.Full);

        // C1 fix: verify quyền sở hữu ngựa qua gRPC HorseLookup (ADR-0006).
        // Trước đây không check -> bất kỳ HorseOwner nào cũng đăng ký được ngựa của người khác.
        var horses = await horseLookup.GetHorsesByIdsAsync(new[] { command.HorseId }, cancellationToken);
        if (!horses.TryGetValue(command.HorseId, out var horse))
            return Result.Failure<RaceEntryDto>(new Error("Horse.NotFound", $"Không tìm thấy ngựa '{command.HorseId}'."));

        if (!horse.IsActive)
            return Result.Failure<RaceEntryDto>(new Error("Horse.Inactive", "Ngựa này đã bị vô hiệu hóa, không thể tham gia cuộc đua."));

        if (horse.OwnerUserId != ownerUserId)
            return Result.Failure<RaceEntryDto>(RaceEntryErrors.NotOwner);

        var entry = RaceEntry.Register(command.RaceId, command.HorseId, ownerUserId);

        entries.Add(entry);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return RaceEntryDto.FromEntry(entry, race.Name);
    }
}
