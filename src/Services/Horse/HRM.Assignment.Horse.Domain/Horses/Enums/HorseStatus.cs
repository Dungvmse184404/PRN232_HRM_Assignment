namespace HRM.Assignment.Horse.Domain.Horses.Enums;

/// <summary>
/// Lifecycle status the owner controls (FR-07). Stored as smallint.
/// There is no approval step — the owner self-manages (ADR-0003).
/// </summary>
public enum HorseStatus : short
{
    Active = 0,
    Retired = 1
}
