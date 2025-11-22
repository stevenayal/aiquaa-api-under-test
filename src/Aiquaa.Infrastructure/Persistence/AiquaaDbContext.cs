using Aiquaa.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aiquaa.Infrastructure.Persistence;

public class AiquaaDbContext : DbContext
{
    public AiquaaDbContext(DbContextOptions<AiquaaDbContext> options) : base(options)
    {
    }

    public DbSet<Myth> Myths { get; set; }
    public DbSet<Character> Characters { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<StoryEvent> StoryEvents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Myth Configuration
        modelBuilder.Entity<Myth>()
            .HasMany(m => m.Characters)
            .WithOne(c => c.AssociatedMyth)
            .HasForeignKey(c => c.AssociatedMythId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Myth>()
            .HasMany(m => m.StoryEvents)
            .WithOne(e => e.Myth)
            .HasForeignKey(e => e.MythId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Myth>()
            .HasMany(m => m.Locations)
            .WithMany(l => l.AssociatedMyths);
    }
}
