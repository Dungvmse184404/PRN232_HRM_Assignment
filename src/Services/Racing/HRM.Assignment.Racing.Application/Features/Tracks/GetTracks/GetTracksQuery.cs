using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Tracks.GetTracks;

public sealed record GetTracksQuery(bool IncludeInactive) : IQuery<IReadOnlyList<TrackDto>>;

internal sealed class GetTracksHandler(ITrackRepository tracks)
    : IQueryHandler<GetTracksQuery, IReadOnlyList<TrackDto>>
{
    public async Task<Result<IReadOnlyList<TrackDto>>> Handle(GetTracksQuery query, CancellationToken cancellationToken)
    {
        var result = await tracks.GetAllAsync(query.IncludeInactive, cancellationToken);
        return Result.Success<IReadOnlyList<TrackDto>>(result.Select(TrackDto.FromTrack).ToList());
    }
}
