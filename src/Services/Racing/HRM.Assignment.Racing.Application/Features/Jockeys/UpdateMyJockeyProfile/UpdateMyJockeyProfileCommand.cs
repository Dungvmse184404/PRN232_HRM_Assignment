using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.UpdateMyJockeyProfile;

/// <summary>Jockey tự điền/cập nhật thông tin chi tiết của mình (License, kinh nghiệm, cân nặng) sau khi tài khoản được tạo.</summary>
public sealed record UpdateMyJockeyProfileCommand(
    string? LicenseNo,
    int? ExperienceYears,
    decimal? WeightKg) : ICommand;
