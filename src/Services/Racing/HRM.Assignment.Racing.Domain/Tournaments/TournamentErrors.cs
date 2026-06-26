using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Racing.Domain.Tournaments;

public static class TournamentErrors
{
    public static Error NotFound(Guid id) =>
        new("Tournament.NotFound", $"Không tìm thấy giải đấu '{id}'.");

    public static readonly Error InvalidDates =
        new("Tournament.InvalidDates", "Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
}
