using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Features.Admin.GradeRacePredictions;

/// <summary>Admin chấm kết quả dự đoán/cược và cấp thưởng cho người đoán đúng (FR-36 + FR-35).</summary>
public sealed record GradeRacePredictionsCommand(
    Guid RaceId,
    Guid WinningHorseId) : ICommand<GradeRacePredictionsResultDto>;
