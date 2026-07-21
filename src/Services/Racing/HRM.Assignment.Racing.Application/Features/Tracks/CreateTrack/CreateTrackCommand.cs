using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Tracks.CreateTrack;

public sealed record CreateTrackCommand(string Name, int LengthM, string? SurfaceType, string? Location) : ICommand;
