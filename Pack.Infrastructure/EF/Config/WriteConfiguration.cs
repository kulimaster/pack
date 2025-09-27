using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Pack.Domain.Entities;
using Pack.Domain.ValueObjects;

namespace Pack.Infrastructure.EF.Config;

internal sealed class WriteConfiguration : IEntityTypeConfiguration<PackingList>, IEntityTypeConfiguration<PackingItem>
{
    public void Configure(EntityTypeBuilder<PackingList> builder)
    {
        builder.HasKey(x => x.Id);
        
        var locationConverter = new ValueConverter<Localization, string>(
            v => v.ToString(),
            v => Localization.Create(v));
        
        var packingListNameConverter = new ValueConverter<PackingListName, string>(
            v => v.ToString(),
            v => new PackingListName(v));
        
        builder
            .Property(x => x.Id)
            .HasConversion(id => id.Value, id => new PackingListId(id));

        builder
            .Property(typeof(Localization), "_localization")
            .HasConversion(locationConverter)
            .HasColumnName("Location");
        
        builder
            .Property(typeof(PackingListName), "_name")
            .HasConversion(packingListNameConverter)
            .HasColumnName("Name");
        
        builder.HasMany(typeof(PackingItem), "_items");
        
        builder.ToTable("PackingLists");
    }

    public void Configure(EntityTypeBuilder<PackingItem> builder)
    {
        builder.Property<Guid>("Id");
        builder.Property(pi => pi.Name);
        builder.Property(pi => pi.Quantity);
        builder.Property(pi => pi.IsPacked);
        builder.ToTable("PackingItems");

    }
}