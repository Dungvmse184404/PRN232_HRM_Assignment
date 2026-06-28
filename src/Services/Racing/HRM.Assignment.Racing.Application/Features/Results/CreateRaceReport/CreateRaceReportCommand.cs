using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Racing.Application.Features.Results.CreateRaceReport;

public sealed record CreateRaceReportCommand(Guid RaceId, string? Summary) : ICommand;
