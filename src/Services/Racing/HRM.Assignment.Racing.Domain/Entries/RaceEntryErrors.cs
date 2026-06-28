using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Racing.Domain.Entries;

public static class RaceEntryErrors
{
    public static Error NotFound(Guid id) =>
        new("RaceEntry.NotFound", $"Không tìm thấy đăng ký tham gia '{id}'.");

    public static readonly Error AlreadyRegistered =
        new("RaceEntry.AlreadyRegistered", "Ngựa này đã được đăng ký tham gia cuộc đua.");

    public static readonly Error NotOwner =
        new("RaceEntry.NotOwner", "Bạn không phải chủ sở hữu của ngựa này.");

    public static readonly Error WrongStatus =
        new("RaceEntry.WrongStatus", "Trạng thái đăng ký không cho phép thực hiện hành động này.");

    public static readonly Error JockeyAlreadyAssigned =
        new("RaceEntry.JockeyAlreadyAssigned", "Ngựa này đã có jockey được xác nhận.");
}

