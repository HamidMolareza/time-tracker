namespace TimeTracker.Domain.Services;

public sealed record ReportingPeriodRange(DateOnly StartDate, DateOnly EndDate)
{
    public bool Contains(DateOnly date) => date >= StartDate && date <= EndDate;
}
