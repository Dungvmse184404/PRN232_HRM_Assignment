using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Identity;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Horse.Infrastructure.Messaging.Consumers;

public sealed class UserRegisteredConsumer(ILogger<UserRegisteredConsumer> logger)
    : IConsumer<UserRegisteredIntegrationEvent>
{
    public Task Consume(ConsumeContext<UserRegisteredIntegrationEvent> context)
    {
        var m = context.Message;
        logger.LogInformation("Horse nhận UserRegistered: {UserId} {Email} roles={Roles}",
            m.UserId, m.Email, m.Roles);
        // TODO: nếu cần, lưu user vào bảng cục bộ của Horse để validate owner khi tạo ngựa.
        return Task.CompletedTask;
    }
}
