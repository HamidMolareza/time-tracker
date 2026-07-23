using Microsoft.EntityFrameworkCore;
using TimeTracker.Domain.Entities;

namespace TimeTracker.Infrastructure.Persistence;

public sealed class TimeTrackerDbContext(DbContextOptions<TimeTrackerDbContext> options) : DbContext(options)
{
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Worklog> Worklogs => Set<Worklog>();
    public DbSet<CompensationRateVersion> CompensationRateVersions => Set<CompensationRateVersion>();
    public DbSet<ReportingPeriod> ReportingPeriods => Set<ReportingPeriod>();
    public DbSet<PayrollSettlement> PayrollSettlements => Set<PayrollSettlement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(160).IsRequired();
            entity.Property(item => item.ExternalReportingLabel).HasMaxLength(80);
        });

        modelBuilder.Entity<Worklog>(entity =>
        {
            entity.Property(item => item.TaskTitle).HasMaxLength(500).IsRequired();
            entity.Property(item => item.ExternalTaskId).HasMaxLength(120);
            entity.Property(item => item.Note).HasMaxLength(2_000);
            entity.Property(item => item.ReportReference).HasMaxLength(200);
            entity.HasIndex(item => new { item.CompanyId, item.WorkDate });
            entity.HasOne(item => item.Company)
                .WithMany(item => item.Worklogs)
                .HasForeignKey(item => item.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CompensationRateVersion>(entity =>
        {
            entity.Property(item => item.OrdinaryHourlyRate).HasPrecision(18, 2);
            entity.Property(item => item.OvertimeMultiplier).HasPrecision(8, 4);
            entity.HasIndex(item => new { item.CompanyId, item.EffectivePeriodStart }).IsUnique();
            entity.HasOne(item => item.Company)
                .WithMany(item => item.RateVersions)
                .HasForeignKey(item => item.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReportingPeriod>(entity =>
        {
            entity.HasIndex(item => new { item.CompanyId, item.StartDate }).IsUnique();
            entity.HasOne(item => item.Company)
                .WithMany(item => item.ReportingPeriods)
                .HasForeignKey(item => item.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PayrollSettlement>(entity =>
        {
            entity.Property(item => item.EstimatedAmount).HasPrecision(18, 2);
            entity.Property(item => item.ActualPaidAmount).HasPrecision(18, 2);
            entity.Property(item => item.Note).HasMaxLength(1_000);
            entity.HasOne(item => item.ReportingPeriod)
                .WithOne(item => item.Settlement)
                .HasForeignKey<PayrollSettlement>(item => item.ReportingPeriodId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
