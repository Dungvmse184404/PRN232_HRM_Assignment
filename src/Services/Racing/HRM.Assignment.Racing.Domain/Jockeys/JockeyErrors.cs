using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Racing.Domain.Jockeys;

public static class JockeyErrors
{
    public static Error NotFound(Guid id) =>
        new("Jockey.NotFound", $"Không tìm thấy jockey '{id}'.");

    public static readonly Error NotFoundForCurrentUser =
        new("Jockey.NotFound", "Tài khoản hiện tại chưa có hồ sơ jockey.");

    public static readonly Error AlreadyExists =
        new("Jockey.AlreadyExists", "Hồ sơ jockey đã tồn tại cho người dùng này.");
}
