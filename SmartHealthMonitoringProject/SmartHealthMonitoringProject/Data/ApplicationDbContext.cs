using Microsoft.EntityFrameworkCore;
using SmartHealthMonitoringProject.Models;

namespace SmartHealthMonitoringProject.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<HealthData> HealthData { get; set; } = null!;
    public DbSet<FallAlert> FallAlerts { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Index để query theo thời gian nhanh hơn
        modelBuilder.Entity<HealthData>()
            .HasIndex(h => h.Timestamp);

        modelBuilder.Entity<FallAlert>()
            .HasIndex(f => f.Timestamp);
    }
}