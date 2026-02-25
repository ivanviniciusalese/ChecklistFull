using Microsoft.EntityFrameworkCore;

namespace ChecklistFull.Data;

public enum ChecklistStatus { Pending = 0, Done = 1 }

public class ChecklistItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public ChecklistStatus Status { get; set; } = ChecklistStatus.Pending;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class AppDbContext : DbContext
{
    public DbSet<ChecklistItem> Items => Set<ChecklistItem>();

    public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<ChecklistItem>();
        e.HasKey(x => x.Id);
        e.Property(x => x.Title).HasMaxLength(140).IsRequired();
        e.HasIndex(x => x.Status);
    }
}