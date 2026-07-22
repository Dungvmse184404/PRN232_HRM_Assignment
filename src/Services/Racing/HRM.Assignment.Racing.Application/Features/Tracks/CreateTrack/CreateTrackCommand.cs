using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Tracks.CreateTrack;

public sealed record CreateTrackCommand(string Name, int LengthM, string? SurfaceType, string? Location) : ICommand<TrackDto>;
