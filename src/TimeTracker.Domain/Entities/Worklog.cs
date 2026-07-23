using TimeTracker.Domain.Enums;

namespace TimeTracker.Domain.Entities;

public sealed class Worklog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public DateOnly WorkDate { get; set; }
    public string TaskTitle { get; set; } = string.Empty;
    public string? ExternalTaskId { get; set; }
    public int DurationMinutes { get; set; }
    public WorklogKind Kind { get; set; }
    public string? Note { get; set; }
    public ReportingStatus ReportingStatus { get; set; } = ReportingStatus.Unreported;
    public DateTime? ReportedAtUtc { get; set; }
    public string? ReportReference { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
