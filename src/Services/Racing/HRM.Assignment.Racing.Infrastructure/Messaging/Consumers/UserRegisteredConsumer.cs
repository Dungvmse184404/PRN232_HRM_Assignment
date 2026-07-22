using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Identity;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Jockeys;
using HRM.Assignment.Racing.Domain.Enums;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Racing.Infrastructure.Messaging.Consumers;

/// <summary>
/// Khi user đăng ký tài khoản với role Jockey (Identity), Racing tự động
/// tạo bản ghi jockeys để có thể gửi lời mời (FR-16).
/// </summary>
public sealed class UserRegisteredConsumer(
    IJockeyRepository jockeys,
    IUnitOfWork unitOfWork,
    ILogger<UserRegisteredConsumer> logger) : IConsumer<UserRegisteredIntegrationEvent>
{
    public async Task Consume(ConsumeContext<UserRegisteredIntegrationEvent> context)
    {
        var m = context.Message;

        // Chỉ tạo Jockey nếu user có role Jockey.
        if (((RoleFlags)m.Roles & RoleFlags.Jockey) == 0)
            return;

        var existing = await jockeys.GetByUserIdAsync(m.UserId);
        if (existing is not null)
            return;

        var jockey = Jockey.Create(m.UserId, m.FullName);
        jockeys.Add(jockey);
        await unitOfWork.SaveChangesAsync();

        logger.LogInformation("Đã tạo Jockey record cho UserId={UserId} {FullName}", m.UserId, m.FullName);
    }
}
