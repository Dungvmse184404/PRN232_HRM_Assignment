using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Horse.Domain.Horses;

/// <summary>Stable, machine-readable errors for the Horses feature set.</summary>
public static class HorseErrors
{
    public static Error NotFound(Guid id) =>
        new("Horse.NotFound", $"Không tìm thấy ngựa '{id}'.");

    /// <summary>The caller is not the owner of the horse (FR-07).</summary>
    public static readonly Error Forbidden =
        new("Horse.Forbidden", "Bạn không có quyền thao tác trên con ngựa này.");

    public static readonly Error DocumentNotFound =
        new("Horse.DocumentNotFound", "Không tìm thấy giấy tờ.");
}
