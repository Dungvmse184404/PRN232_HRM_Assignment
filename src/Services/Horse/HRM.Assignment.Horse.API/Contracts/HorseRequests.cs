using HRM.Assignment.Horse.Domain.Horses.Enums;

namespace HRM.Assignment.Horse.API.Contracts;

public sealed record CreateHorseRequest(
    string Name,
    HorseGender Gender,
    DateOnly? DateOfBirth,
    string? Breed,
    string? Color,
    decimal? WeightKg,
    decimal? HeightCm);

public sealed record UpdateHorseRequest(
    string Name,
    HorseGender Gender,
    DateOnly? DateOfBirth,
    string? Breed,
    string? Color,
    decimal? WeightKg,
    decimal? HeightCm);

public sealed record ChangeStatusRequest(HorseStatus Status);

public sealed record AddDocumentRequest(string DocType, string FileUrl);
