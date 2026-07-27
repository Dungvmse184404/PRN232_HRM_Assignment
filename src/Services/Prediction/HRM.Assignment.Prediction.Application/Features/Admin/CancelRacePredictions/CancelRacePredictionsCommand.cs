using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Features.Admin.CancelRacePredictions;

/// <summary>
/// Admin hủy toàn bộ cược đang chờ chấm của 1 race (vd race bị Cancelled bên Racing service) -
/// route riêng, tách khỏi GradeRacePredictions (mục 11.4, PREDICTION_BETTING_PLAN.md).
/// Hoàn 100% stake cho mọi spectator đã cược, không giữ house cut (không phải lỗi của họ).
/// </summary>
public sealed record CancelRacePredictionsCommand(Guid RaceId) : ICommand<CancelRacePredictionsResultDto>;
