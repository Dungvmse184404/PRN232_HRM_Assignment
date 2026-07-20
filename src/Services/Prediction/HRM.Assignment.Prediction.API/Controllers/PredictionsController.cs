using System.Security.Claims;
using HRM.Assignment.Prediction.Domain.Predictions;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;
using HRM.Assignment.Prediction.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PredictionEntity = HRM.Assignment.Prediction.Domain.Predictions.Prediction;

namespace HRM.Assignment.Prediction.API.Controllers;

[ApiController]
[Route("api/predictions")]
public sealed class PredictionsController(PredictionDbContext db) : ControllerBase
{
    // FR-33: Spectator dự đoán kết quả cuộc đua
    [HttpPost]
    [Authorize(Roles = "Spectator")]
    public async Task<IActionResult> SubmitPrediction(
        SubmitPredictionRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var spectatorUserId))
        {
            return Unauthorized(new { message = "Không xác định được người dùng hiện tại." });
        }

        if (request.RaceId == Guid.Empty || request.PredictedWinnerHorseId == Guid.Empty)
        {
            return BadRequest(new { message = "RaceId và PredictedWinnerHorseId là bắt buộc." });
        }

        var config = await db.PredictionConfigs
            .AsNoTracking()
            .Where(x => x.RaceId == request.RaceId && x.IsActive)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (config is not null &&
            config.PredictionDeadline is not null &&
            DateTime.UtcNow > config.PredictionDeadline.Value)
        {
            return BadRequest(new { message = "Đã quá hạn dự đoán cho cuộc đua này." });
        }

        var alreadyPredicted = await db.Predictions.AnyAsync(
            x => x.RaceId == request.RaceId && x.SpectatorUserId == spectatorUserId,
            cancellationToken);

        if (alreadyPredicted)
        {
            return Conflict(new { message = "Bạn đã dự đoán cho cuộc đua này rồi." });
        }

        var prediction = PredictionEntity.Submit(
            request.RaceId,
            spectatorUserId,
            request.PredictedWinnerHorseId);

        db.Predictions.Add(prediction);
        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Dự đoán kết quả cuộc đua thành công.",
            predictionId = prediction.Id,
            prediction.RaceId,
            prediction.SpectatorUserId,
            prediction.PredictedWinnerHorseId,
            prediction.Status,
            prediction.CreatedAtUtc
        });
    }

    // FR-34: Spectator theo dõi kết quả dự đoán của mình
    [HttpGet("me")]
    [Authorize(Roles = "Spectator")]
    public async Task<IActionResult> GetMyPredictions(CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var spectatorUserId))
        {
            return Unauthorized(new { message = "Không xác định được người dùng hiện tại." });
        }

        var rewards = await db.PredictionRewards
            .AsNoTracking()
            .Where(x => x.SpectatorUserId == spectatorUserId)
            .ToListAsync(cancellationToken);

        var predictions = await db.Predictions
            .AsNoTracking()
            .Where(x => x.SpectatorUserId == spectatorUserId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new
            {
                predictionId = x.Id,
                x.RaceId,
                x.PredictedWinnerHorseId,
                x.Status,
                x.CreatedAtUtc,
                x.LockedAtUtc
            })
            .ToListAsync(cancellationToken);

        var result = predictions.Select(x =>
        {
            var reward = rewards.FirstOrDefault(r => r.PredictionId == x.predictionId);

            return new
            {
                x.predictionId,
                x.RaceId,
                x.PredictedWinnerHorseId,
                x.Status,
                x.CreatedAtUtc,
                x.LockedAtUtc,
                reward = reward is null
                    ? null
                    : new
                    {
                        rewardId = reward.Id,
                        reward.RewardType,
                        reward.Amount,
                        reward.Status,
                        reward.CreatedAtUtc
                    }
            };
        });

        return Ok(result);
    }

    // FR-35: Spectator xem thông báo thưởng dự đoán
    [HttpGet("me/rewards")]
    [Authorize(Roles = "Spectator")]
    public async Task<IActionResult> GetMyRewards(CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var spectatorUserId))
        {
            return Unauthorized(new { message = "Không xác định được người dùng hiện tại." });
        }

        var rewards = await db.PredictionRewards
            .AsNoTracking()
            .Where(x => x.SpectatorUserId == spectatorUserId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new
            {
                rewardId = x.Id,
                x.PredictionId,
                x.RewardType,
                x.Amount,
                x.Status,
                x.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return Ok(rewards);
    }

    // FR-35: Spectator đánh dấu đã nhận thông báo thưởng
    [HttpPost("me/rewards/{rewardId:guid}/mark-notified")]
    [Authorize(Roles = "Spectator")]
    public async Task<IActionResult> MarkRewardAsNotified(Guid rewardId, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var spectatorUserId))
        {
            return Unauthorized(new { message = "Không xác định được người dùng hiện tại." });
        }

        var reward = await db.PredictionRewards.FirstOrDefaultAsync(
            x => x.Id == rewardId && x.SpectatorUserId == spectatorUserId,
            cancellationToken);

        if (reward is null)
        {
            return NotFound(new { message = "Không tìm thấy phần thưởng dự đoán." });
        }

        if (reward.Status == RewardStatus.Pending)
        {
            reward.ChangeStatus(RewardStatus.Notified);
            await db.SaveChangesAsync(cancellationToken);
        }

        return Ok(new { message = "Đã đánh dấu thông báo thưởng là đã nhận." });
    }

    // FR-36: Admin tạo cấu hình dự đoán cho cuộc đua
    [HttpPost("admin/configs")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateConfig(
        CreatePredictionConfigRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var adminUserId))
        {
            return Unauthorized(new { message = "Không xác định được người dùng hiện tại." });
        }

        if (request.RaceId == Guid.Empty)
        {
            return BadRequest(new { message = "RaceId là bắt buộc." });
        }

        var hasActiveConfig = await db.PredictionConfigs.AnyAsync(
            x => x.RaceId == request.RaceId && x.IsActive,
            cancellationToken);

        if (hasActiveConfig)
        {
            return Conflict(new { message = "Cuộc đua này đã có cấu hình dự đoán đang hoạt động." });
        }

        var config = PredictionConfig.Create(
            request.RaceId,
            request.Rules,
            request.RewardType,
            request.RewardValue,
            request.PredictionDeadline,
            adminUserId);

        db.PredictionConfigs.Add(config);
        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Tạo cấu hình dự đoán thành công.",
            configId = config.Id,
            config.RaceId,
            config.Rules,
            config.RewardType,
            config.RewardValue,
            config.PredictionDeadline,
            config.IsActive,
            config.CreatedBy,
            config.CreatedAtUtc
        });
    }

    // FR-36: Admin xem danh sách cấu hình dự đoán
    [HttpGet("admin/configs")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetConfigs(CancellationToken cancellationToken)
    {
        var configs = await db.PredictionConfigs
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new
            {
                configId = x.Id,
                x.RaceId,
                x.Rules,
                x.RewardType,
                x.RewardValue,
                x.PredictionDeadline,
                x.IsActive,
                x.CreatedBy,
                x.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return Ok(configs);
    }

    // FR-36: Admin tắt cấu hình dự đoán
    [HttpPatch("admin/configs/{configId:guid}/disable")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DisableConfig(Guid configId, CancellationToken cancellationToken)
    {
        var config = await db.PredictionConfigs.FirstOrDefaultAsync(x => x.Id == configId, cancellationToken);

        if (config is null)
        {
            return NotFound(new { message = "Không tìm thấy cấu hình dự đoán." });
        }

        config.Disable();
        await db.SaveChangesAsync(cancellationToken);

        return Ok(new { message = "Đã tắt cấu hình dự đoán." });
    }

    // FR-36: Admin bật lại cấu hình dự đoán
    [HttpPatch("admin/configs/{configId:guid}/enable")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EnableConfig(Guid configId, CancellationToken cancellationToken)
    {
        var config = await db.PredictionConfigs.FirstOrDefaultAsync(x => x.Id == configId, cancellationToken);

        if (config is null)
        {
            return NotFound(new { message = "Không tìm thấy cấu hình dự đoán." });
        }

        config.Enable();
        await db.SaveChangesAsync(cancellationToken);

        return Ok(new { message = "Đã bật cấu hình dự đoán." });
    }

    // FR-36: Admin xem toàn bộ dự đoán
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllPredictions(CancellationToken cancellationToken)
    {
        var predictions = await db.Predictions
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new
            {
                predictionId = x.Id,
                x.RaceId,
                x.SpectatorUserId,
                x.PredictedWinnerHorseId,
                x.Status,
                x.CreatedAtUtc,
                x.LockedAtUtc
            })
            .ToListAsync(cancellationToken);

        return Ok(predictions);
    }

    // FR-36 + FR-35: Admin chấm kết quả dự đoán và cấp thưởng cho người đoán đúng
    [HttpPost("admin/races/{raceId:guid}/grade")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GradeRacePredictions(
        Guid raceId,
        GradeRacePredictionsRequest request,
        CancellationToken cancellationToken)
    {
        if (request.WinningHorseId == Guid.Empty)
        {
            return BadRequest(new { message = "WinningHorseId là bắt buộc." });
        }

        var predictions = await db.Predictions
            .Where(x => x.RaceId == raceId)
            .ToListAsync(cancellationToken);

        if (predictions.Count == 0)
        {
            return NotFound(new { message = "Chưa có dự đoán nào cho cuộc đua này." });
        }

        var config = await db.PredictionConfigs
            .AsNoTracking()
            .Where(x => x.RaceId == raceId && x.IsActive)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        var correctCount = 0;
        var wrongCount = 0;
        var rewardCreatedCount = 0;

        foreach (var prediction in predictions)
        {
            var isCorrect = prediction.PredictedWinnerHorseId == request.WinningHorseId;
            prediction.Grade(isCorrect);

            if (isCorrect)
            {
                correctCount++;

                var rewardExists = await db.PredictionRewards.AnyAsync(
                    x => x.PredictionId == prediction.Id,
                    cancellationToken);

                if (!rewardExists && config is not null)
                {
                    var reward = PredictionReward.Grant(
                        prediction.Id,
                        prediction.SpectatorUserId,
                        config.RewardType,
                        config.RewardValue);

                    db.PredictionRewards.Add(reward);
                    rewardCreatedCount++;
                }
            }
            else
            {
                wrongCount++;
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Chấm kết quả dự đoán thành công.",
            raceId,
            request.WinningHorseId,
            totalPredictions = predictions.Count,
            correctCount,
            wrongCount,
            rewardCreatedCount
        });
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        var value =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("sub") ??
            User.FindFirstValue("userId") ??
            User.FindFirstValue("uid") ??
            User.FindFirstValue("nameid");

        return Guid.TryParse(value, out userId);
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