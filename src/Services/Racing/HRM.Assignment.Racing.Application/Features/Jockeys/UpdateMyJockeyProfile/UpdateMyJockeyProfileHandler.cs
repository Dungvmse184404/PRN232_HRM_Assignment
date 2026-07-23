using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Jockeys;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.UpdateMyJockeyProfile;

internal sealed class UpdateMyJockeyProfileHandler(
    IJockeyRepository jockeys,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateMyJockeyProfileCommand>
{
    public async Task<Result> Handle(UpdateMyJockeyProfileCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
            return Result.Failure(Error.Unauthorized("Chưa đăng nhập."));

        var jockey = await jockeys.GetByUserIdAsync(userId, cancellationToken);
        if (jockey is null)
            return Result.Failure(JockeyErrors.NotFoundForCurrentUser);

        jockey.UpdateProfile(command.LicenseNo, command.ExperienceYears, command.WeightKg);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
