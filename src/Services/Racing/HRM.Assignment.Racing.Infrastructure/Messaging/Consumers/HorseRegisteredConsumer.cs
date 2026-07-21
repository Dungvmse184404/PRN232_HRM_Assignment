using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Horse;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Racing.Infrastructure.Messaging.Consumers;

/// <summary>
/// Khi một ngựa mới được tạo (Horse service), Racing lưu lại thông tin cơ bản
/// để validate khi Horse Owner đăng ký ngựa tham gia cuộc đua.
/// </summary>
public sealed class HorseRegisteredConsumer(
    ILogger<HorseRegisteredConsumer> logger) : IConsumer<HorseRegisteredIntegrationEvent>
{
    public Task Consume(ConsumeContext<HorseRegisteredIntegrationEvent> context)
    {
        var m = context.Message;
        logger.LogInformation("Racing nhận HorseRegistered: {HorseId} {Name} Owner={OwnerUserId}",
            m.HorseId, m.Name, m.OwnerUserId);
        // TODO: lưu vào bảng horse_cache nếu cần validate cross-service
        return Task.CompletedTask;
    }
}
