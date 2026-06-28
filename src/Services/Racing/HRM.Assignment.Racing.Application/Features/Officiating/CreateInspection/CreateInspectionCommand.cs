using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Officiating.CreateInspection;

public sealed record CreateInspectionCommand(Guid RaceEntryId, InspectionResult Result, string? Note) : ICommand;
