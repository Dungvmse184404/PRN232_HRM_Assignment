using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Tracks;

namespace HRM.Assignment.Racing.Application.Features.Tracks.CreateTrack;

internal sealed class CreateTrackHandler(
    ITrackRepository tracks,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateTrackCommand>
{
    public async Task<Result> Handle(CreateTrackCommand command, CancellationToken cancellationToken)
    {
        var track = Track.Create(
            command.Name.Trim(),
            command.LengthM,
            string.IsNullOrWhiteSpace(command.SurfaceType) ? null : command.SurfaceType.Trim(),
            string.IsNullOrWhiteSpace(command.Location) ? null : command.Location.Trim());

        tracks.Add(track);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
