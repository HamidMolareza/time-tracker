namespace TimeTracker.Domain.Entities;

public sealed class PayrollSettlement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReportingPeriodId { get; set; }
    public ReportingPeriod ReportingPeriod { get; set; } = null!;
    public decimal EstimatedAmount { get; set; }
    public decimal ActualPaidAmount { get; set; }
    public DateOnly PaidOn { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
