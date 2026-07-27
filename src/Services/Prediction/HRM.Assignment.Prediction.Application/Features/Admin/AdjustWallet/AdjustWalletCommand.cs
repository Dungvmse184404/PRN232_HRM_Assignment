using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Features.Admin.AdjustWallet;

/// <summary>
/// Admin điều chỉnh thủ công số dư ví của 1 spectator (FR-43) - phục vụ seed/test và hỗ trợ
/// vận hành khi chưa có kênh "nạp điểm thật". Amount dương = cộng, âm = trừ.
/// </summary>
public sealed record AdjustWalletCommand(
    Guid SpectatorUserId,
    decimal Amount,
    string? Note) : ICommand<WalletDto>;
