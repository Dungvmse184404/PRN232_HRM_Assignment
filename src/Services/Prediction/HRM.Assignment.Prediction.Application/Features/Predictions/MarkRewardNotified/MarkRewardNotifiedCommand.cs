using HRM.Assignment.Prediction.Application.Common.Messaging;

namespace HRM.Assignment.Prediction.Application.Features.Predictions.MarkRewardNotified;

/// <summary>Spectator đánh dấu đã nhận thông báo thưởng (FR-35).</summary>
public sealed record MarkRewardNotifiedCommand(Guid RewardId) : ICommand;
