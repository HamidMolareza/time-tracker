using System.Globalization;
using TimeTracker.Domain.Services;

namespace TimeTracker.Domain.Tests;

public sealed class ReportingPeriodCalculatorTests
{
    private static readonly PersianCalendar PersianCalendar = new();

    [Fact]
    public void FifteenthStartDayPutsFourteenthInPreviousPeriod()
    {
        var workDate = Jalali(1405, 5, 14);

        var range = ReportingPeriodCalculator.Calculate(workDate, 15);

        Assert.Equal(Jalali(1405, 4, 15), range.StartDate);
        Assert.Equal(Jalali(1405, 5, 14), range.EndDate);
    }

    [Fact]
    public void FifteenthStartDayStartsNewPeriodOnFifteenth()
    {
        var workDate = Jalali(1405, 5, 15);

        var range = ReportingPeriodCalculator.Calculate(workDate, 15);

        Assert.Equal(Jalali(1405, 5, 15), range.StartDate);
        Assert.Equal(Jalali(1405, 6, 14), range.EndDate);
    }

    [Fact]
    public void FirstStartDayUsesJalaliCalendarMonth()
    {
        var range = ReportingPeriodCalculator.Calculate(Jalali(1405, 12, 29), 1);

        Assert.Equal(Jalali(1405, 12, 1), range.StartDate);
        Assert.Equal(Jalali(1405, 12, PersianCalendar.GetDaysInMonth(1405, 12)), range.EndDate);
    }

    [Fact]
    public void JalaliDateFormatterUsesJalaliYearMonthAndDay()
    {
        var formatted = JalaliDateFormatter.Format(Jalali(1405, 5, 1));

        Assert.Equal("1405/05/01", formatted);
    }

    private static DateOnly Jalali(int year, int month, int day) =>
        DateOnly.FromDateTime(PersianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0));
}
