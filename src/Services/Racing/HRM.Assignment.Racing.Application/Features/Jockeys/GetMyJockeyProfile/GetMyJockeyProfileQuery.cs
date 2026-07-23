using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.GetMyJockeyProfile;

/// <summary>Jockey xem hồ sơ chi tiết của chính mình (để điền/sửa License, kinh nghiệm, cân nặng).</summary>
public sealed record GetMyJockeyProfileQuery : IQuery<JockeyDto>;
