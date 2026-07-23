using TimeTracker.Domain.Enums;
using TimeTracker.Domain.Services;

namespace TimeTracker.Domain.Tests;

public sealed class PayCalculatorTests
{
    [Fact]
    public void OvertimeUsesConfiguredMultiplier()
    {
        var actual = PayCalculator.Calculate(100_000m, 1.40m, 90, WorklogKind.Overtime);

        Assert.Equal(210_000m, actual);
    }

    [Fact]
    public void OrdinaryWorkIgnoresOvertimeMultiplier()
    {
        var actual = PayCalculator.Calculate(100_000m, 1.40m, 30, WorklogKind.Ordinary);

        Assert.Equal(50_000m, actual);
    }
}
