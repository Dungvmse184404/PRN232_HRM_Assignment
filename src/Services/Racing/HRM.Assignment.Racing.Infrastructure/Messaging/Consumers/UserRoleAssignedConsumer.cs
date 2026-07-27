using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Identity;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Jockeys;
using HRM.Assignment.Racing.Domain.Enums;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Racing.Infrastructure.Messaging.Consumers;

/// <summary>
/// Khi Admin gán role Jockey cho user (Identity), Racing tạo hoặc kích hoạt
/// bản ghi jockeys tương ứng.
/// </summary>
public sealed class UserRoleAssignedConsumer(
    IJockeyRepository jockeys,
    IUserLookupClient userLookup,
    IUnitOfWork unitOfWork,
    ILogger<UserRoleAssignedConsumer> logger) : IConsumer<UserRoleAssignedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<UserRoleAssignedIntegrationEvent> context)
    {
        var m = context.Message;

        // Chỉ xử lý nếu có role Jockey.
        if (((RoleFlags)m.Roles & RoleFlags.Jockey) == 0)
            return;

        var existing = await jockeys.GetByUserIdAsync(m.UserId);
        if (existing is not null)
            return; // Đã có Jockey record

        // Không có fullName trong event này - cần gọi REST/gRPC tới Identity
        // Tạm thời tạo với fullName rỗng sẽ được cập nhật sau
        var users = await userLookup.GetUsersByIdsAsync([m.UserId], context.CancellationToken);
        var fullName = users.TryGetValue(m.UserId, out var user)
            ? user.FullName
            : "(chờ cập nhật)";
        var jockey = Jockey.Create(m.UserId, fullName);
        jockeys.Add(jockey);
        await unitOfWork.SaveChangesAsync();

        logger.LogInformation("Đã tạo Jockey record từ UserRoleAssigned cho UserId={UserId}", m.UserId);
    }
}
