using HRM.Assignment.Racing.Domain.Officiating;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IOfficiatingRepository
{
    Task<RefereeAssignment?> GetAssignmentAsync(Guid raceId, Guid refereeUserId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAssignmentAsync(Guid raceId, Guid refereeUserId, CancellationToken cancellationToken = default);
    Task<Guid> GetRaceIdByEntryAsync(Guid raceEntryId, CancellationToken cancellationToken = default);
    void AddAssignment(RefereeAssignment assignment);
    void AddInspection(HorseInspection inspection);
    void AddViolation(Violation violation);
}
