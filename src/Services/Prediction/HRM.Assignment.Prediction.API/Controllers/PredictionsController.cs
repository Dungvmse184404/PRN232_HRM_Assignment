using HRM.Assignment.Prediction.API.Common;
using HRM.Assignment.Prediction.Application.Features.Admin.AdjustWallet;
using HRM.Assignment.Prediction.Application.Features.Admin.CancelRacePredictions;
using HRM.Assignment.Prediction.Application.Features.Admin.CreatePredictionConfig;
using HRM.Assignment.Prediction.Application.Features.Admin.DisablePredictionConfig;
using HRM.Assignment.Prediction.Application.Features.Admin.EnablePredictionConfig;
using HRM.Assignment.Prediction.Application.Features.Admin.GetAllPredictions;
using HRM.Assignment.Prediction.Application.Features.Admin.GetPendingBetsSummary;
using HRM.Assignment.Prediction.Application.Features.Admin.GetPredictionConfigs;
using HRM.Assignment.Prediction.Application.Features.Admin.GradeRacePredictions;
using HRM.Assignment.Prediction.Application.Features.Predictions.GetMyPredictions;
using HRM.Assignment.Prediction.Application.Features.Predictions.GetMyRewards;
using HRM.Assignment.Prediction.Application.Features.Predictions.GetMyWallet;
using HRM.Assignment.Prediction.Application.Features.Predictions.GetMyWalletTransactions;
using HRM.Assignment.Prediction.Application.Features.Forecasts.GenerateRaceForecast;
using HRM.Assignment.Prediction.Application.Features.Forecasts.GetRaceForecast;
using HRM.Assignment.Prediction.Application.Features.Predictions.GetRaceHorseBets;
using HRM.Assignment.Prediction.Application.Features.Predictions.MarkRewardNotified;
using HRM.Assignment.Prediction.Application.Features.Predictions.SubmitPrediction;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Prediction.API.Controllers;

/// <summary>Spectator đặt cược / dự đoán kết quả cuộc đua (FR-33..36).</summary>
[ApiController]
[Route("api/predictions")]
[Authorize]
public sealed class PredictionsController(ISender sender) : ControllerBase
{
    /// <summary>Spectator đặt cược / dự đoán ngựa thắng (FR-33).</summary>
    [HttpPost]
    [Authorize(Roles = "Spectator")]
    public async Task<IActionResult> SubmitPrediction(
        SubmitPredictionRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new SubmitPredictionCommand(request.RaceId, request.PredictedWinnerHorseId, request.StakeAmount), cancellationToken);
        return result.ToActionResult("Gửi dự đoán thành công.");
    }

    /// <summary>Spectator xem số dư ví điểm ảo của mình (FR-41).</summary>
    [HttpGet("me/wallet")]
    [Authorize(Roles = "Spectator")]
    public async Task<IActionResult> GetMyWallet(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetMyWalletQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Spectator xem lịch sử giao dịch ví của mình (FR-41).</summary>
    [HttpGet("me/wallet/transactions")]
    [Authorize(Roles = "Spectator")]
    public async Task<IActionResult> GetMyWalletTransactions(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetMyWalletTransactionsQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Spectator theo dõi các dự đoán / cược của mình (FR-34).</summary>
    [HttpGet("me")]
    [Authorize(Roles = "Spectator")]
    public async Task<IActionResult> GetMyPredictions(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetMyPredictionsQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Spectator xem thông báo thưởng dự đoán (FR-35).</summary>
    [HttpGet("me/rewards")]
    [Authorize(Roles = "Spectator")]
    public async Task<IActionResult> GetMyRewards(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetMyRewardsQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Spectator đánh dấu đã nhận thông báo thưởng (FR-35).</summary>
    [HttpPost("me/rewards/{rewardId:guid}/mark-notified")]
    [Authorize(Roles = "Spectator")]
    public async Task<IActionResult> MarkRewardAsNotified(Guid rewardId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new MarkRewardNotifiedCommand(rewardId), cancellationToken);
        return result.ToActionResult("Đã đánh dấu thông báo thưởng là đã nhận.");
    }

    /// <summary>
    /// "Xem ngựa đã đặt cược" - số lượt spectator dự đoán mỗi ngựa sẽ thắng trong 1 cuộc đua.
    /// Bất kỳ role nào đã đăng nhập đều xem được (giống RacesController.GetById).
    /// </summary>
    [HttpGet("races/{raceId:guid}/horse-bets")]
    public async Task<IActionResult> GetRaceHorseBets(Guid raceId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRaceHorseBetsQuery(raceId), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Xem dự đoán AI (xác suất top-1 mỗi ngựa) cho 1 cuộc đua. Mọi role đã đăng nhập đều xem được.
    /// Tỉ lệ cược gợi ý (SuggestedOdds) CHỈ trả về cho Admin - AI dự đoán tách khỏi chức năng cược.
    /// </summary>
    [HttpGet("races/{raceId:guid}/ai-forecast")]
    public async Task<IActionResult> GetRaceForecast(Guid raceId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GetRaceForecastQuery(raceId, IncludeOdds: User.IsInRole("Admin")), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Admin tạo / cập nhật dự đoán AI cho 1 cuộc đua. Dùng lại forecast còn hạn trong cache trừ khi
    /// <c>forceRegenerate=true</c>. Feed thẳng dữ liệu ngựa + lịch sử cho Ollama, không gọi tool.
    /// </summary>
    [HttpPost("admin/races/{raceId:guid}/ai-forecast")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GenerateRaceForecast(
        Guid raceId, [FromQuery] bool forceRegenerate, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GenerateRaceForecastCommand(raceId, forceRegenerate), cancellationToken);
        return result.ToActionResult("Tạo dự đoán AI thành công.");
    }

    /// <summary>Admin tạo cấu hình dự đoán / cược cho 1 cuộc đua (FR-36).</summary>
    [HttpPost("admin/configs")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateConfig(
        CreatePredictionConfigRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreatePredictionConfigCommand(
            request.RaceId, request.Rules, request.RewardType,
            request.RewardValue, request.PredictionDeadline,
            request.MinStake, request.MaxStake, request.HouseCutPercent), cancellationToken);
        return result.ToActionResult("Tạo cấu hình dự đoán thành công.");
    }

    /// <summary>Admin xem danh sách cấu hình dự đoán (FR-36).</summary>
    [HttpGet("admin/configs")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetConfigs(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetPredictionConfigsQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Admin tắt cấu hình dự đoán (FR-36).</summary>
    [HttpPatch("admin/configs/{configId:guid}/disable")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DisableConfig(Guid configId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DisablePredictionConfigCommand(configId), cancellationToken);
        return result.ToActionResult("Đã tắt cấu hình dự đoán.");
    }

    /// <summary>Admin bật lại cấu hình dự đoán (FR-36).</summary>
    [HttpPatch("admin/configs/{configId:guid}/enable")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EnableConfig(Guid configId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new EnablePredictionConfigCommand(configId), cancellationToken);
        return result.ToActionResult("Đã bật cấu hình dự đoán.");
    }

    /// <summary>Admin xem toàn bộ dự đoán / cược (FR-36).</summary>
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllPredictions(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAllPredictionsQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Admin chấm kết quả dự đoán / cược và cấp thưởng cho người đoán đúng (FR-36 + FR-35).</summary>
    [HttpPost("admin/races/{raceId:guid}/grade")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GradeRacePredictions(
        Guid raceId, GradeRacePredictionsRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GradeRacePredictionsCommand(raceId, request.WinningHorseId), cancellationToken);
        return result.ToActionResult("Chấm kết quả dự đoán thành công.");
    }

    /// <summary>
    /// Admin xem trước tác động hoàn tiền của 1 race (số cược + tổng điểm đang Submitted) - dùng
    /// để hiện popup "sẽ hoàn X tiền cho Y người" trước khi hủy race, hoặc kiểm tra race đã hủy
    /// còn sót cược chưa hoàn hay không (mục 14, PREDICTION_BETTING_PLAN.md).
    /// </summary>
    [HttpGet("admin/races/{raceId:guid}/pending-bets-summary")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetPendingBetsSummary(Guid raceId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetPendingBetsSummaryQuery(raceId), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Admin hủy toàn bộ cược đang chờ chấm của 1 race (vd race bị Cancelled bên Racing) và hoàn
    /// 100% điểm cược cho spectator - route riêng, tách khỏi grade (mục 11.4 trong plan).
    /// </summary>
    [HttpPost("admin/races/{raceId:guid}/cancel-predictions")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CancelRacePredictions(Guid raceId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CancelRacePredictionsCommand(raceId), cancellationToken);
        return result.ToActionResult("Đã hủy và hoàn điểm dự đoán cho cuộc đua.");
    }

    /// <summary>Admin điều chỉnh thủ công số dư ví của 1 spectator (FR-43, seed/hỗ trợ vận hành).</summary>
    [HttpPost("admin/wallets/{userId:guid}/adjust")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdjustWallet(
        Guid userId, AdjustWalletRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new AdjustWalletCommand(userId, request.Amount, request.Note), cancellationToken);
        return result.ToActionResult("Đã điều chỉnh ví.");
    }

    public sealed record SubmitPredictionRequest(
        Guid RaceId,
        Guid PredictedWinnerHorseId,
        decimal StakeAmount);

    public sealed record CreatePredictionConfigRequest(
        Guid RaceId,
        string? Rules,
        RewardType RewardType,
        decimal? RewardValue,
        DateTime? PredictionDeadline,
        decimal? MinStake,
        decimal? MaxStake,
        decimal? HouseCutPercent);

    public sealed record GradeRacePredictionsRequest(
        Guid WinningHorseId);

    public sealed record AdjustWalletRequest(
        decimal Amount,
        string? Note);
}
