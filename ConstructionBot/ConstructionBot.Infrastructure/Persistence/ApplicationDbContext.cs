using ConstructionBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConstructionBot.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Worker> Workers => Set<Worker>();
    public DbSet<Photo> Photos => Set<Photo>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Worker>()
            .HasMany(w => w.Photos)
            .WithOne(p => p.Worker)
            .HasForeignKey(p => p.WorkerId);

        modelBuilder.Entity<Worker>()
            .HasMany(w => w.Reviews)
            .WithOne(r => r.Worker)
            .HasForeignKey(r => r.WorkerId);

        base.OnModelCreating(modelBuilder);
    }
}
