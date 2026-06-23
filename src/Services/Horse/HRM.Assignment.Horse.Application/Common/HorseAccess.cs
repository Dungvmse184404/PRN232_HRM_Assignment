using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Domain.Horses;

namespace HRM.Assignment.Horse.Application.Common;

/// <summary>
/// Loads a horse for mutation and enforces that the caller owns it
/// (FR-07). Admins may act on any horse for oversight.
/// </summary>
internal static class HorseAccess
{
    public static async Task<Result<Domain.Horses.Horse>> LoadOwnedAsync(
        IHorseRepository horses,
        ICurrentUser currentUser,
        Guid horseId,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
            return Result.Failure<Domain.Horses.Horse>(Error.Unauthorized("Cần đăng nhập."));

        var horse = await horses.GetByIdAsync(horseId, cancellationToken);
        if (horse is null)
            return Result.Failure<Domain.Horses.Horse>(HorseErrors.NotFound(horseId));

        if (horse.OwnerUserId != userId && !currentUser.IsInRole("Admin"))
            return Result.Failure<Domain.Horses.Horse>(HorseErrors.Forbidden);

        return horse;
    }
}
