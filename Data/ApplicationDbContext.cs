using LostFoundCore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LostFoundCore.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Item> Items { get; set; }
    public DbSet<Match> Matches { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Desactivar eliminación en cascada para Match -> LostItem / FoundItem
        builder.Entity<Match>()
            .HasOne(m => m.LostItem)
            .WithMany()
            .HasForeignKey(m => m.LostItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Match>()
            .HasOne(m => m.FoundItem)
            .WithMany()
            .HasForeignKey(m => m.FoundItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
