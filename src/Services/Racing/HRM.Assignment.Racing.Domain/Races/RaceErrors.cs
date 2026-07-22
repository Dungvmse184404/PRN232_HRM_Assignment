using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Racing.Domain.Races;

public static class RaceErrors
{
    public static Error NotFound(Guid id) =>
        new("Race.NotFound", $"Không tìm thấy cuộc đua '{id}'.");

    public static readonly Error Full =
        new("Race.Full", "Cuộc đua đã đủ số ngựa tham gia.");

    public static readonly Error RegistrationClosed =
        new("Race.RegistrationClosed", "Đã hết hạn đăng ký tham gia cuộc đua.");

    public static readonly Error NotScheduled =
        new("Race.NotScheduled", "Cuộc đua chưa mở đăng ký.");

    public static readonly Error TrackNotFound =
        new("Race.TrackNotFound", "Không tìm thấy đường đua.");

    public static readonly Error TimeConflict =
        new("Race.TimeConflict", "Đã có cuộc đua trên đường đua này trong khung giờ này.");

    public static readonly Error DuplicateRounds =
        new("Race.DuplicateRounds", "Số thứ tự vòng đua không được trùng nhau.");

    public static Error InvalidStatusTransition(RaceStatus from, RaceStatus to) =>
        new("Race.InvalidStatusTransition",
            $"Không thể chuyển trạng thái cuộc đua từ '{from}' sang '{to}'.");

    public static Error InvalidStatus(RaceStatus status) =>
        new("Race.InvalidStatus",
            $"Không thể thực hiện hành động khi cuộc đua đang ở trạng thái '{status}'.");

    public static readonly Error CannotDelete =
        new("Race.CannotDelete", "Chỉ có thể xóa cuộc đua khi đang ở trạng thái đã lên lịch và chưa có đăng ký tham gia.");
}
