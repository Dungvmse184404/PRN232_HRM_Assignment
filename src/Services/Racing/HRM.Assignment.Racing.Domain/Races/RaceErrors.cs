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
}
