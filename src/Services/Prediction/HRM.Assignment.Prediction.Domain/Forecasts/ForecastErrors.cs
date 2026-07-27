using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Prediction.Domain.Forecasts;

public static class ForecastErrors
{
    public static Error RaceDataUnavailable(Guid raceId) =>
        new("Forecast.RaceDataUnavailable",
            $"Không lấy được dữ liệu cuộc đua '{raceId}' từ Racing (không tồn tại hoặc service không phản hồi).");

    public static readonly Error EmptyField =
        new("Forecast.EmptyField", "Cuộc đua chưa có ngựa nào được duyệt tham dự để dự đoán.");

    public static readonly Error AiUnavailable =
        new("Forecast.AiUnavailable", "Dịch vụ AI không phản hồi. Vui lòng thử lại sau.");

    public static readonly Error AiUnparseable =
        new("Forecast.AiUnparseable", "AI trả về kết quả không hợp lệ. Vui lòng thử lại.");

    public static Error NotFound(Guid raceId) =>
        new("Forecast.NotFound", $"Chưa có dự đoán AI nào cho cuộc đua '{raceId}'.");
}
