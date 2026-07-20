using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Identity.Domain.Users;

/// <summary>Stable, machine-readable errors for the Users feature set.</summary>
public static class UserErrors
{
    public static readonly Error EmailAlreadyUsed =
        new("User.EmailAlreadyUsed", "Email đã được sử dụng.");

    public static readonly Error InvalidCredentials =
        new("User.InvalidCredentials", "Sai thông tin đăng nhập.");

    public static readonly Error AccountLocked =
        new("User.AccountLocked", "Tài khoản đã bị khóa.");

    public static readonly Error InvalidRefreshToken =
        new("User.InvalidRefreshToken", "Refresh token không hợp lệ hoặc đã hết hạn.");

    public static Error NotFound(Guid id) =>
        new("User.NotFound", $"Không tìm thấy tài khoản '{id}'.");

    /// <summary>Checked synchronously via gRPC (Horse.HorseLookup) before soft-deleting an account.</summary>
    public static Error HasActiveHorses(int count) =>
        new("User.HasActiveHorses", $"Không thể xóa tài khoản: còn {count} ngựa đang hoạt động thuộc sở hữu.");
}
