using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Tracks;

namespace HRM.Assignment.Racing.Application.Features.Tracks.RestoreTrack;

internal sealed class RestoreTrackHandler(
    ITrackRepository tracks,
    IUnitOfWork unitOfWork) : ICommandHandler<RestoreTrackCommand>
{
    public async Task<Result> Handle(RestoreTrackCommand command, CancellationToken cancellationToken)
    {
        var track = await tracks.GetByIdAsync(command.TrackId, cancellationToken);
        if (track is null)
            return Result.Failure(TrackErrors.NotFound(command.TrackId));

        track.Restore();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
