using HRM.Assignment.Horse.Domain.Horses;

namespace HRM.Assignment.Horse.Application.Common.Models;

/// <summary>Read model of a horse profile (FR-06..08).</summary>
public sealed record HorseDto(
    Guid Id,
    Guid OwnerUserId,
    string Name,
    short Gender,
    string GenderName,
    DateOnly? DateOfBirth,
    string? Breed,
    string? Color,
    decimal? WeightKg,
    decimal? HeightCm,
    string Status,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    IReadOnlyList<HorseDocumentDto> Documents,
    // Enriched via gRPC (Identity.UserLookup) after the base read - null if the owner
    // wasn't resolved (Identity unreachable, or the id no longer exists there).
    string? OwnerEmail = null,
    string? OwnerFullName = null)
{
    public static HorseDto FromHorse(Domain.Horses.Horse horse) => new(
        horse.Id,
        horse.OwnerUserId,
        horse.Name,
        (short)horse.Gender,
        horse.Gender.ToString(),
        horse.DateOfBirth,
        horse.Breed,
        horse.Color,
        horse.WeightKg,
        horse.HeightCm,
        horse.Status.ToString(),
        horse.IsActive,
        horse.CreatedAtUtc,
        horse.UpdatedAtUtc,
        horse.Documents.Select(HorseDocumentDto.FromDocument).ToArray());
}

public sealed record HorseDocumentDto(Guid Id, string DocType, string FileUrl, DateTime UploadedAtUtc)
{
    public static HorseDocumentDto FromDocument(HorseDocument doc) =>
        new(doc.Id, doc.DocType, doc.FileUrl, doc.UploadedAtUtc);
}

/// <summary>
/// Lightweight projection used by the gRPC HorseLookup.GetHorsesByIds service - deliberately
/// excludes Documents/dates so a batched lookup doesn't drag along data callers don't need.
/// </summary>
public sealed record HorseSummaryDto(Guid Id, string Name, Guid OwnerUserId, bool IsActive);
