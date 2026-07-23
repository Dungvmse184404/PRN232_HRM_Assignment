using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.UpdateJockeyProfile;

/// <summary>FR-22: Admin cập nhật thông tin chi tiết jockey (License, kinh nghiệm, cân nặng).</summary>
public sealed record UpdateJockeyProfileCommand(
    Guid JockeyId,
    string? LicenseNo,
    int? ExperienceYears,
    decimal? WeightKg) : ICommand;
