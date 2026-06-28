using System;

namespace HRM.Assignment.Racing.Application.Common.Models;

public sealed record RaceReportDto(Guid Id, Guid RaceId, Guid RefereeUserId, string? Summary, DateTime CreatedAtUtc);
