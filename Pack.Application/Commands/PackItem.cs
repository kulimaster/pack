using Pack.Shared.Abstractions.Commands;

namespace Pack.Application.Commands;

public record PackItem(Guid PackingListId, string Name) : ICommand;