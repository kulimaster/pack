using Pack.Shared.Abstractions.Commands;

namespace Pack.Application.Commands;

public record AddPackingItem(Guid PackingListId, string Name, int Quantity) : ICommand;