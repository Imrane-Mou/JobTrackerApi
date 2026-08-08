using JobTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTrackerApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<JobApplication> Applications => Set<JobApplication>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<StatusHistory> StatusHistories => Set<StatusHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.ToTable("Applications");
            entity.HasIndex(a => a.Status);

            entity.HasMany(a => a.Contacts).WithOne(c => c.Application)
                  .HasForeignKey(c => c.ApplicationId).OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(a => a.Documents).WithOne(d => d.Application)
                  .HasForeignKey(d => d.ApplicationId).OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(a => a.StatusHistories).WithOne(h => h.Application)
                  .HasForeignKey(h => h.ApplicationId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
