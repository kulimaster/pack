using Pack.Shared.Abstractions.Commands;

namespace Pack.Application.Commands;

public record DeletePackingList(Guid PackingListId) : ICommand;
