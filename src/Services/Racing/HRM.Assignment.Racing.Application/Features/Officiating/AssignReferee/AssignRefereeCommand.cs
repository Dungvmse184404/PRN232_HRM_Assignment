using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Racing.Application.Features.Officiating.AssignReferee;

public sealed record AssignRefereeCommand(Guid RaceId, Guid RefereeUserId) : ICommand;
