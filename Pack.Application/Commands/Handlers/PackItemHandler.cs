using Pack.Domain.Repositories;
using Pack.Shared.Abstractions.Commands;

namespace Pack.Application.Commands.Handlers;

internal sealed class PackItemHandler(IPackingListRepository repository) : ICommandHandler<AddPackingItem>
{
    public async Task HandleAsync(AddPackingItem command)
    {
        var packingList = await repository.GetAsync(command.PackingListId);
        
        if (packingList is null)
        {
            throw new System.Exception("Packing list not found.");
        }
        
        packingList.PackItem(command.Name);
        await repository.UpdateAsync(packingList);
    }
}