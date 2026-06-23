namespace HRM.Assignment.Horse.Domain.Horses;

/// <summary>
/// Persistence boundary for the <see cref="Horse"/> aggregate (write side).
/// Operates on active (not soft-deleted) horses unless stated otherwise.
/// </summary>
public interface IHorseRepository
{
    /// <summary>Loads a horse with its documents for mutation.</summary>
    Task<Horse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    void Add(Horse horse);
}
