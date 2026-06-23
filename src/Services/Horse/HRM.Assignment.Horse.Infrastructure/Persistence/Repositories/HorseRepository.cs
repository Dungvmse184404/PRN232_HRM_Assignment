using HRM.Assignment.Horse.Domain.Horses;
using Microsoft.EntityFrameworkCore;
using HorseEntity = HRM.Assignment.Horse.Domain.Horses.Horse;

namespace HRM.Assignment.Horse.Infrastructure.Persistence.Repositories;

internal sealed class HorseRepository(HorseDbContext context) : IHorseRepository
{
    private readonly HorseDbContext _context = context;

    public Task<HorseEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Horses
            .Include(h => h.Documents)
            .FirstOrDefaultAsync(h => h.Id == id && h.IsActive, cancellationToken);

    public void Add(HorseEntity horse) => _context.Horses.Add(horse);
}
