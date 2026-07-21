using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Horse;
using HRM.Assignment.Racing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Racing.Infrastructure.Messaging.Consumers;

/// <summary>
/// Khi một ngựa bị xóa mềm (Horse service), Racing cascade soft-delete
/// tất cả race_entries, race_results, jockey_invitations liên quan (ADR-0004).
/// </summary>
public sealed class HorseDeletedConsumer(
    RacingDbContext db,
    ILogger<HorseDeletedConsumer> logger) : IConsumer<HorseDeletedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<HorseDeletedIntegrationEvent> context)
    {
        var m = context.Message;
        logger.LogInformation("Racing cascade soft-delete cho HorseId={HorseId}", m.HorseId);

        var entries = await db.RaceEntries.Where(e => e.HorseId == m.HorseId && e.IsActive).ToListAsync();
        foreach (var entry in entries)
            entry.Deactivate();

        var results = await db.RaceResults.Where(r => r.HorseId == m.HorseId && r.IsActive).ToListAsync();
        foreach (var result in results)
            result.Deactivate();

        await db.SaveChangesAsync();
        logger.LogInformation("Đã xóa mềm {EntryCount} entries, {ResultCount} results cho HorseId={HorseId}",
            entries.Count, results.Count, m.HorseId);
    }
}
