using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.ApproveEntry;

public sealed record ApproveEntryCommand(Guid EntryId) : ICommand;
