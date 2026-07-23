using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Jockeys;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.UpdateJockeyProfile;

internal sealed class UpdateJockeyProfileHandler(
    IJockeyRepository jockeys,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateJockeyProfileCommand>
{
    public async Task<Result> Handle(UpdateJockeyProfileCommand command, CancellationToken cancellationToken)
    {
        var jockey = await jockeys.GetByIdAsync(command.JockeyId, cancellationToken);
        if (jockey is null)
            return Result.Failure(JockeyErrors.NotFound(command.JockeyId));

        jockey.UpdateProfile(command.LicenseNo, command.ExperienceYears, command.WeightKg);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
