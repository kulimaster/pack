using Microsoft.EntityFrameworkCore;
using Pack.Domain.Entities;
using Pack.Infrastructure.EF.Config;
using Pack.Infrastructure.EF.Models;

namespace Pack.Infrastructure.EF.Contexts;

internal sealed class ReadDbContext : DbContext
{
    public DbSet<PackingListReadModel> PackingLists { get; set; }
    
    public ReadDbContext(DbContextOptions<ReadDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("packing");

        var configuration = new ReadConfiguration();
        modelBuilder.ApplyConfiguration<PackingListReadModel>(configuration);
        modelBuilder.ApplyConfiguration<PackingItemReadModel>(configuration);
    }
}