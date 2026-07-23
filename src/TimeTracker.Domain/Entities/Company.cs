namespace TimeTracker.Domain.Entities;

public sealed class Company
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public int ReportingPeriodStartDay { get; set; }
    public bool UsesExternalReporting { get; set; }
    public string? ExternalReportingLabel { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<Worklog> Worklogs { get; set; } = new List<Worklog>();
    public ICollection<CompensationRateVersion> RateVersions { get; set; } = new List<CompensationRateVersion>();
    public ICollection<ReportingPeriod> ReportingPeriods { get; set; } = new List<ReportingPeriod>();
}
