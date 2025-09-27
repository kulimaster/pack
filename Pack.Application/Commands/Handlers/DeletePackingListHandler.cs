using Pack.Domain.Repositories;
using Pack.Shared.Abstractions.Commands;

namespace Pack.Application.Commands.Handlers;

internal sealed class DeletePackingListHandler(IPackingListRepository repository) : ICommandHandler<DeletePackingList>
{
    public async Task HandleAsync(DeletePackingList command)
    {
        var packingList = await repository.GetAsync(command.PackingListId);

        if (packingList is null)
        {
            throw new System.Exception("Packing list not found.");
        }
        
        await repository.DeleteAsync(command.PackingListId);
    }
}