using System.Text;
using System.Text.Json;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Common.Ai;

/// <summary>
/// Builds the feed-direct forecast prompt: one system message stating the rules + output schema,
/// one user message carrying the race field as JSON. Pure/static so it is unit-testable.
/// </summary>
public static class ForecastPrompt
{
    public const string SystemPrompt =
        "Bạn là chuyên gia phân tích đua ngựa. Dựa CHỈ trên dữ liệu được cung cấp (lịch sử mùa giải " +
        "của từng ngựa, phong độ nài, cự ly và đường đua), hãy ước tính xác suất thắng của mỗi ngựa. " +
        "KHÔNG bịa thông tin ngoài dữ liệu. Trả về DUY NHẤT một JSON đúng schema sau, không thêm chữ nào khác:\n" +
        "{\"horses\":[{\"horseId\":\"<guid>\",\"winProbability\":<số thực 0..1>,\"reasoning\":\"<ngắn gọn>\"}]}\n" +
        "Tổng winProbability của tất cả ngựa nên xấp xỉ 1. Mỗi ngựa trong dữ liệu phải xuất hiện đúng một lần.";

    public static IReadOnlyList<AiChatMessage> Build(RaceForecastInputData data)
    {
        var payload = new
        {
            race = new
            {
                name = data.RaceName,
                track = data.TrackName,
                distanceM = data.DistanceM,
                scheduledStartUtc = data.ScheduledStartUtc.ToUniversalTime().ToString("O")
            },
            horses = data.Horses.Select(h => new
            {
                horseId = h.HorseId.ToString(),
                horseName = h.HorseName ?? string.Empty,
                jockeyName = h.JockeyName ?? string.Empty,
                laneNo = h.LaneNo,
                seasonRaces = h.SeasonRaces,
                seasonWins = h.SeasonWins,
                seasonTop3 = h.SeasonTop3,
                seasonPoints = h.SeasonPoints,
                jockeyWinRate = Math.Round(h.JockeyWinRate, 3),
                jockeyAvgRank = Math.Round(h.JockeyAvgRank, 2)
            })
        };

        var json = JsonSerializer.Serialize(payload, JsonOpts);

        var user = new StringBuilder()
            .AppendLine("Dữ liệu cuộc đua và các ngựa tham dự:")
            .AppendLine(json)
            .Append("Hãy trả về JSON xác suất thắng theo schema đã nêu.")
            .ToString();

        return new[]
        {
            new AiChatMessage(AiChatRoles.System, SystemPrompt),
            new AiChatMessage(AiChatRoles.User, user)
        };
    }

    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false
    };
}
