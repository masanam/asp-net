using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options){}

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<User>  Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<User>( e =>
        {
            e.HasKey(u=>u.Id);
            e.HasIndex(u=>u.Email).IsUnique();
            e.Property(u=>u.Email).IsRequired().HasMaxLength(150);
            e.Property(u=>u.Name).IsRequired().HasMaxLength(100);
        });
        mb.Entity<RefreshToken>(e =>
        {
            e.HasKey(t => t.Id);
            e.HasIndex(t => t.Token).IsUnique();
            e.Property(t => t.Token).IsRequired().HasMaxLength(512);
            e.HasOne(t => t.User).WithMany()
                .HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
        });
        mb.Entity<TaskItem>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Title).IsRequired().HasMaxLength(200);
            e.HasOne( t => t.User).WithMany( u => u.Tasks)
                .HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
        });
        mb.Entity<TaskItem>()
        .HasOne(t => t.User)
        .WithMany(u => u.Tasks)
        .HasForeignKey(t => t.UserId)
        .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<TaskItem>(e=> {
        e.HasIndex(t => new { t.UserId, t.IsCompleted})
        .HasDatabaseName("IX_Tasks_Userid_IsCompleted");
        e.HasIndex(t => t.DueDate)
        .HasDatabaseName("IX_Tasks_DueDate");
    });
    }
    
}