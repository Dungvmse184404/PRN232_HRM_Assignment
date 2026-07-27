using HRM.Assignment.Prediction.Domain.Predictions;

namespace HRM.Assignment.Prediction.Application.Common.Abstractions;

public interface IWalletRepository
{
    Task<SpectatorWallet?> GetBySpectatorIdAsync(Guid spectatorUserId, CancellationToken cancellationToken = default);

    /// <summary>Batch fetch - dùng khi chấm điểm cả 1 race để tránh N+1 query.</summary>
    Task<List<SpectatorWallet>> GetBySpectatorIdsAsync(
        IEnumerable<Guid> spectatorUserIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy ví hiện có, hoặc tạo mới với <paramref name="initialBalance"/> nếu spectator chưa có ví -
    /// fallback cho trường hợp <c>UserRegisteredConsumer</c> chưa kịp chạy / lỗi lúc đăng ký (vd
    /// RabbitMQ tạm gián đoạn), tránh lỗi "Wallet.NotFound" khi spectator đặt cược/xem ví.
    /// Nếu tạo mới, ghi kèm 1 <see cref="WalletTransaction"/> loại InitialGrant. KHÔNG tự
    /// SaveChanges - caller chịu trách nhiệm gọi <c>IUnitOfWork.SaveChangesAsync</c>.
    /// </summary>
    Task<SpectatorWallet> GetOrCreateBySpectatorIdAsync(
        Guid spectatorUserId, decimal initialBalance, CancellationToken cancellationToken = default);

    void Add(SpectatorWallet wallet);

    void AddTransaction(WalletTransaction transaction);
}
