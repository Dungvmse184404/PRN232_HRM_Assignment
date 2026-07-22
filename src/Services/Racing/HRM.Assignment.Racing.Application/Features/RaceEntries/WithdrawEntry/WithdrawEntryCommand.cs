using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.WithdrawEntry;

/// <summary>Horse Owner withdraws their entry (FR-15). Registered/Approved → Withdrawn.</summary>
public sealed record WithdrawEntryCommand(Guid EntryId) : ICommand;
