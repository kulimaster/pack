using Pack.Domain.Repositories;
using Pack.Domain.ValueObjects;
using Pack.Shared.Abstractions.Commands;

namespace Pack.Application.Commands.Handlers;

internal sealed class AddPackingItemHandler(IPackingListRepository repository) : ICommandHandler<AddPackingItem>
{
    public async Task HandleAsync(AddPackingItem command)
    {
        var packingList = await repository.GetAsync(command.PackingListId);

        if (packingList is null)
        {
            throw new System.Exception("Packing list not found.");
        }
        
        var packingItem = new PackingItem(command.Name, command.Quantity);
        packingList.AddItem(packingItem);
        
        await repository.UpdateAsync(packingList);
    }
}