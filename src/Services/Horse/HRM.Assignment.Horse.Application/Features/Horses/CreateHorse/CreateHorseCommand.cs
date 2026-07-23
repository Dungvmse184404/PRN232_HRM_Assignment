using HRM.Assignment.Horse.Application.Common.Messaging;
using HRM.Assignment.Horse.Application.Common.Models;
using HRM.Assignment.Horse.Domain.Horses.Enums;

namespace HRM.Assignment.Horse.Application.Features.Horses.CreateHorse;

/// <summary>
/// Registers a new horse profile owned by the current user (FR-06).
/// No approval step - Active immediately (ADR-0003).
/// </summary>
public sealed record CreateHorseCommand(
    string Name,
    HorseGender Gender,
    DateOnly? DateOfBirth,
    string? Breed,
    string? Color,
    decimal? WeightKg,
    decimal? HeightCm) : ICommand<HorseDto>;
