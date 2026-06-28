using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Racing.Application.Features.Results.ConfirmRaceResult;

public sealed record ConfirmRaceResultCommand(Guid RaceResultId) : ICommand;
