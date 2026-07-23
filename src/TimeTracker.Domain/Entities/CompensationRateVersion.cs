namespace TimeTracker.Domain.Entities;

public sealed class CompensationRateVersion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public DateOnly EffectivePeriodStart { get; set; }
    public decimal OrdinaryHourlyRate { get; set; }
    public decimal OvertimeMultiplier { get; set; } = 1.40m;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
