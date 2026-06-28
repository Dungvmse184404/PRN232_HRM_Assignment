using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IOfficiatingQueries
{
    Task<IEnumerable<AssignedRaceDto>> GetAssignedRacesAsync(Guid refereeUserId, CancellationToken cancellationToken = default);
    Task<IEnumerable<HorseInspectionDto>> GetInspectionsByRaceAsync(Guid raceId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ViolationDto>> GetViolationsByRaceAsync(Guid raceId, CancellationToken cancellationToken = default);
}
