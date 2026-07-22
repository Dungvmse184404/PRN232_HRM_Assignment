using HRM.Assignment.Prediction.API.Common;
using HRM.Assignment.Prediction.Application.Features.Admin.CreatePredictionConfig;
using HRM.Assignment.Prediction.Application.Features.Admin.DisablePredictionConfig;
using HRM.Assignment.Prediction.Application.Features.Admin.EnablePredictionConfig;
using HRM.Assignment.Prediction.Application.Features.Admin.GetAllPredictions;
using HRM.Assignment.Prediction.Application.Features.Admin.GetPredictionConfigs;
using HRM.Assignment.Prediction.Application.Features.Admin.GradeRacePredictions;
using HRM.Assignment.Prediction.Application.Features.Predictions.GetMyPredictions;
using HRM.Assignment.Prediction.Application.Features.Predictions.GetMyRewards;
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
            new SubmitPredictionCommand(request.RaceId, request.PredictedWinnerHorseId), cancellationToken);
        return result.ToActionResult("Đặt cược / dự đoán thành công.");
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
    /// "Xem ngựa đã đặt cược" — số lượt spectator dự đoán mỗi ngựa sẽ thắng trong 1 cuộc đua.
    /// Bất kỳ role nào đã đăng nhập đều xem được (giống RacesController.GetById).
    /// </summary>
    [HttpGet("races/{raceId:guid}/horse-bets")]
    public async Task<IActionResult> GetRaceHorseBets(Guid raceId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRaceHorseBetsQuery(raceId), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Admin tạo cấu hình dự đoán / cược cho 1 cuộc đua (FR-36).</summary>
    [HttpPost("admin/configs")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateConfig(
        CreatePredictionConfigRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreatePredictionConfigCommand(
            request.RaceId, request.Rules, request.RewardType,
            request.RewardValue, request.PredictionDeadline), cancellationToken);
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

    public sealed record SubmitPredictionRequest(
        Guid RaceId,
        Guid PredictedWinnerHorseId);

    public sealed record CreatePredictionConfigRequest(
        Guid RaceId,
        string? Rules,
        RewardType RewardType,
        decimal? RewardValue,
        DateTime? PredictionDeadline);

    public sealed record GradeRacePredictionsRequest(
        Guid WinningHorseId);
}
