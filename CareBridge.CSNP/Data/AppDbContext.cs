using Microsoft.EntityFrameworkCore;
using CareBridge.CSNP.Models;

namespace CareBridge.CSNP.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Application> Applications { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<EligibilityDecision> EligibilityDecisions { get; set; }
    public DbSet<ExceptionQueue> ExceptionQueues { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<ComplianceReport> ComplianceReports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Indexes
        modelBuilder.Entity<Application>()
            .HasIndex(a => a.MemberId);
        modelBuilder.Entity<Application>()
            .HasIndex(a => a.EffectiveDate);

        modelBuilder.Entity<Document>()
            .HasIndex(d => d.ApplicationId);

        modelBuilder.Entity<EligibilityDecision>()
            .HasIndex(e => e.ApplicationId);

        modelBuilder.Entity<ExceptionQueue>()
            .HasIndex(e => e.Ownership);
        modelBuilder.Entity<ExceptionQueue>()
            .HasIndex(e => e.SLA);

        modelBuilder.Entity<AuditLog>()
            .HasIndex(a => a.UserId);
        modelBuilder.Entity<AuditLog>()
            .HasIndex(a => a.Timestamp);

        modelBuilder.Entity<ComplianceReport>()
            .HasIndex(r => r.GeneratedAt);

        // SQL Server: disable cascade delete globally to avoid multiple cascade paths
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var fk in entityType.GetForeignKeys())
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
