using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Tracks;

namespace HRM.Assignment.Racing.Application.Features.Tracks.UpdateTrack;

internal sealed class UpdateTrackHandler(
    ITrackRepository tracks,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateTrackCommand, TrackDto>
{
    public async Task<Result<TrackDto>> Handle(UpdateTrackCommand command, CancellationToken cancellationToken)
    {
        var track = await tracks.GetByIdAsync(command.TrackId, cancellationToken);
        if (track is null)
            return Result.Failure<TrackDto>(TrackErrors.NotFound(command.TrackId));

        track.UpdateDetails(
            command.Name.Trim(),
            command.LengthM,
            string.IsNullOrWhiteSpace(command.SurfaceType) ? null : command.SurfaceType.Trim(),
            string.IsNullOrWhiteSpace(command.Location) ? null : command.Location.Trim());

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TrackDto.FromTrack(track);
    }
}
