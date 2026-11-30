using Microsoft.EntityFrameworkCore;
using ReFound.Models;

namespace ReFound.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<FoundItem> FoundItems { get; set; } = null!;
    public DbSet<ClaimRequest> ClaimRequests { get; set; } = null!;
    public DbSet<LostItemReport> LostItemReports { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<ClaimRequest>()
            .HasOne<FoundItem>()
            .WithMany()
            .HasForeignKey(c => c.FoundItemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LostItemReport>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(r => r.ReporterUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ClaimRequest>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(c => c.ClaimantUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}