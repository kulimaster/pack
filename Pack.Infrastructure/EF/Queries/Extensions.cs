using Pack.Application.DTO;
using Pack.Domain.ValueObjects;
using Pack.Infrastructure.EF.Models;

namespace Pack.Infrastructure.Queries;

internal static class Extensions
{
    public static PackingListDto AsDto(this PackingListReadModel readModel)
    {
        return new PackingListDto
        {
            Id = readModel.Id,
            Name = readModel.Name,
            Location = new LocalizationDto
            {
                City = readModel.Location.City,
                Country = readModel.Location.Country,
            },
            Items = readModel.Items?.Select(item => new PackingItemDto
            {
                Name = item.Name,
                Quantity = item.Quantity,
                IsPacked = item.IsPacked
            }).ToList()
        };
    }
}