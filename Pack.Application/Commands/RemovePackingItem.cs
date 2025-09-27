using Pack.Shared.Abstractions.Commands;

namespace Pack.Application.Commands.Handlers;

public record RemovePackingItem(Guid PackingListId, string Name) : ICommand;