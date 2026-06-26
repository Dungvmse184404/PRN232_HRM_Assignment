using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.ConfirmHorseEntry;

public sealed record ConfirmHorseEntryCommand(Guid EntryId) : ICommand;
