using TimeTracker.Domain.Enums;

namespace TimeTracker.Domain.Entities;

public sealed class ReportingPeriod
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public ReportingPeriodStatus Status { get; set; } = ReportingPeriodStatus.Open;
    public PayrollSettlement? Settlement { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
