using Pack.Domain.ValueObjects;

namespace Pack.Application.DTO;

public class PackingListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public LocalizationDto Location { get; set; }
    public IEnumerable<PackingItemDto>? Items { get; set; } = new List<PackingItemDto>();
}