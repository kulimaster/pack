using Pack.Application.Exception;
using Pack.Application.Services;
using Pack.Domain.Factories;
using Pack.Domain.Repositories;
using Pack.Domain.ValueObjects;
using Pack.Shared.Abstractions.Commands;

namespace Pack.Application.Commands.Handlers;

public class CreatePackingListWithItemsHandler(
    IPackingListRepository repository,
    IPackingListFactory factory,
    IWeatherService weatherService,
    IPackingListReadService readService) : ICommandHandler<CreatePackingListWithItems>
{
    public async Task HandleAsync(CreatePackingListWithItems command)
    {
        var (id, name, days, gender, localizationWriteModel) = command;
        if (await readService.ExistByNameAsync(name))
        {
            throw new PackingListAlreadyExistsException(name);
        }

        var localization = new Localization(localizationWriteModel.City, localizationWriteModel.Country);
        var weather = await weatherService.GetWeatherAsync(localization);

        if (weather is null)
        {
            throw new MissingLocalizationWeatherException(localization);
        }

        var packingList = factory.CreateWithDefaultItems(
            id,
            name,
            days,
            gender,
            weather.Temperature,
            localization);

        await repository.AddAsync(packingList);

    }
}