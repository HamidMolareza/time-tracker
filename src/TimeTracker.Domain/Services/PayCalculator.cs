using TimeTracker.Domain.Enums;

namespace TimeTracker.Domain.Services;

public static class PayCalculator
{
    public static decimal Calculate(decimal ordinaryHourlyRate, decimal overtimeMultiplier, int durationMinutes, WorklogKind kind)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(ordinaryHourlyRate);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(overtimeMultiplier);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(durationMinutes);

        var multiplier = kind == WorklogKind.Overtime ? overtimeMultiplier : 1m;
        return decimal.Round(ordinaryHourlyRate * durationMinutes / 60m * multiplier, 2, MidpointRounding.AwayFromZero);
    }
}
