using Microsoft.EntityFrameworkCore;
using StoreTracker.Core.Entities;

namespace StoreTracker.Infrastructure.Data;

public class StoreTrackerDbContext : DbContext
{
    public StoreTrackerDbContext(DbContextOptions<StoreTrackerDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Simplified configuration for demo - using data annotations from the entity
    }
}