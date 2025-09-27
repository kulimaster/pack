using Pack.Domain.ValueObjects;

namespace Pack.Infrastructure.EF.Models;

internal class PackingListReadModel
{
    public Guid Id { get; set; }
    public int Version { get; set; }
    public string Name { get; set; }
    public LocalizationReadModel Location { get; set; }
    public ICollection<PackingItemReadModel> Items { get; set; }
}