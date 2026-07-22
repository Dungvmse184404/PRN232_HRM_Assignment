using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Tournaments;

public static class TournamentErrors
{
    public static Error NotFound(Guid id) =>
        new("Tournament.NotFound", $"Không tìm thấy giải đấu '{id}'.");

    public static readonly Error InvalidDates =
        new("Tournament.InvalidDates", "Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");

    public static Error InvalidStatusTransition(TournamentStatus from, TournamentStatus to) =>
        new("Tournament.InvalidStatusTransition",
            $"Không thể chuyển trạng thái giải đấu từ '{from}' sang '{to}'.");

    public static readonly Error AlreadyStarted =
        new("Tournament.AlreadyStarted", "Không thể sửa giải đấu đang diễn ra, đã kết thúc hoặc đã hủy.");

    public static readonly Error CannotDelete =
        new("Tournament.CannotDelete", "Chỉ có thể xóa giải đấu khi đang ở trạng thái bản nháp và chưa có cuộc đua.");
}
