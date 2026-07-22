using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.RejectEntry;

/// <summary>Admin rejects a race entry (FR-15). Registered → Rejected.</summary>
public sealed record RejectEntryCommand(Guid EntryId) : ICommand;
