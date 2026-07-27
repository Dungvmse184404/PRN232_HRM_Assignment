namespace HRM.Assignment.Prediction.Application.Common.Models;

/// <summary>
/// "Xem ngựa đã đặt cược" - số lượt spectator dự đoán mỗi ngựa sẽ thắng trong 1 cuộc đua.
/// HorseId là cross-service ref sang Horse; không cache tên (xem gap trong erd-summary.md, ADR-0006 revised),
/// FE tự enrich tên ngựa qua Horse service khi cần.
/// </summary>
public sealed record RaceHorseBetDto(Guid HorseId, int BetCount, decimal TotalStake);

public sealed record RaceHorseBetsSummaryDto(
    Guid RaceId,
    int TotalPredictions,
    decimal TotalPool,
    IReadOnlyList<RaceHorseBetDto> Horses);
