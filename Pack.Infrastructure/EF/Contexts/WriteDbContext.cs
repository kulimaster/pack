using Microsoft.EntityFrameworkCore;
using Pack.Domain.Entities;
using Pack.Domain.ValueObjects;
using Pack.Infrastructure.EF.Config;

namespace Pack.Infrastructure.EF.Contexts;

internal sealed class WriteDbContext : DbContext
{
    public DbSet<PackingList> PackingLists { get; set; }
    
    public WriteDbContext(DbContextOptions<ReadDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("packing");

        var configuration = new WriteConfiguration();
        modelBuilder.ApplyConfiguration<PackingList>(configuration);
        modelBuilder.ApplyConfiguration<PackingItem>(configuration);
    }
}