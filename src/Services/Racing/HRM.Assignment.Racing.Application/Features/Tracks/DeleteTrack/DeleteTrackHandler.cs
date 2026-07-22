using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Tracks;

namespace HRM.Assignment.Racing.Application.Features.Tracks.DeleteTrack;

internal sealed class DeleteTrackHandler(
    ITrackRepository tracks,
    IUnitOfWork unitOfWork) : ICommandHandler<DeleteTrackCommand>
{
    public async Task<Result> Handle(DeleteTrackCommand command, CancellationToken cancellationToken)
    {
        var track = await tracks.GetByIdAsync(command.TrackId, cancellationToken);
        if (track is null)
            return Result.Failure(TrackErrors.NotFound(command.TrackId));

        track.SoftDelete();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
