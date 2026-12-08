using IssueManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace IssueManagement.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Issue> Issues => Set<Issue>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Username).HasMaxLength(50).IsRequired();
            e.Property(u => u.PasswordHash).HasMaxLength(500).IsRequired();
            e.Property(u => u.DisplayName).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Issue>(e =>
        {
            e.Property(i => i.Title).HasMaxLength(200).IsRequired();
            e.Property(i => i.Description).IsRequired();
            e.Property(i => i.Status).HasConversion<int>();

            e.HasIndex(i => i.Status);
            e.HasIndex(i => i.AssignedUserId);
            e.HasIndex(i => i.CreatedBy);

            e.HasOne(i => i.AssignedUser)
             .WithMany()
             .HasForeignKey(i => i.AssignedUserId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(i => i.Creator)
             .WithMany()
             .HasForeignKey(i => i.CreatedBy)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(i => i.Updater)
             .WithMany()
             .HasForeignKey(i => i.UpdatedBy)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
