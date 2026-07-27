using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Identity;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Options;
using MassTransit;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HRM.Assignment.Prediction.Infrastructure.Messaging.Consumers;

/// <summary>
/// Khi user đăng ký tài khoản với role Spectator (Identity), Prediction tự động mở ví
/// điểm ảo ban đầu để có thể đặt cược ngay (FR-37). Copy pattern từ
/// Racing.Infrastructure.Messaging.Consumers.UserRegisteredConsumer (tạo Jockey khi có role Jockey).
/// Số điểm ban đầu đọc từ config <see cref="WalletOptions.InitialBalance"/> (appsettings section
/// "Wallet"), không hardcode - cùng logic tạo ví với fallback lazy-create ở
/// <see cref="IWalletRepository.GetOrCreateBySpectatorIdAsync"/> để tránh trùng code.
/// </summary>
public sealed class UserRegisteredConsumer(
    IWalletRepository wallets,
    IOptions<WalletOptions> walletOptions,
    IUnitOfWork unitOfWork,
    ILogger<UserRegisteredConsumer> logger) : IConsumer<UserRegisteredIntegrationEvent>
{
    public async Task Consume(ConsumeContext<UserRegisteredIntegrationEvent> context)
    {
        var m = context.Message;

        // Chỉ mở ví nếu user có role Spectator.
        if (((RoleFlags)m.Roles & RoleFlags.Spectator) == 0)
            return;

        var existing = await wallets.GetBySpectatorIdAsync(m.UserId);
        if (existing is not null)
            return;

        await wallets.GetOrCreateBySpectatorIdAsync(m.UserId, walletOptions.Value.InitialBalance);
        await unitOfWork.SaveChangesAsync();

        logger.LogInformation(
            "Đã mở ví điểm ảo cho spectator UserId={UserId}, balance ban đầu={Balance}",
            m.UserId, walletOptions.Value.InitialBalance);
    }
}
