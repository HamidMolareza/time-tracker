using System.Globalization;

namespace TimeTracker.Domain.Services;

public static class ReportingPeriodCalculator
{
    private static readonly PersianCalendar PersianCalendar = new();

    public static ReportingPeriodRange Calculate(DateOnly workDate, int startDay)
    {
        if (startDay is < 1 or > 31)
        {
            throw new ArgumentOutOfRangeException(nameof(startDay), "The reporting-period start day must be between 1 and 31.");
        }

        var gregorianDate = workDate.ToDateTime(TimeOnly.MinValue);
        var year = PersianCalendar.GetYear(gregorianDate);
        var month = PersianCalendar.GetMonth(gregorianDate);
        var day = PersianCalendar.GetDayOfMonth(gregorianDate);

        var startMonth = month;
        var startYear = year;
        var daysInCurrentMonth = PersianCalendar.GetDaysInMonth(year, month);
        var effectiveStartDay = Math.Min(startDay, daysInCurrentMonth);

        if (day < effectiveStartDay)
        {
            startMonth--;
            if (startMonth == 0)
            {
                startMonth = 12;
                startYear--;
            }
        }

        var daysInStartMonth = PersianCalendar.GetDaysInMonth(startYear, startMonth);
        var start = DateOnly.FromDateTime(PersianCalendar.ToDateTime(
            startYear,
            startMonth,
            Math.Min(startDay, daysInStartMonth),
            0,
            0,
            0,
            0));

        var nextMonth = startMonth + 1;
        var nextYear = startYear;
        if (nextMonth == 13)
        {
            nextMonth = 1;
            nextYear++;
        }

        var daysInNextMonth = PersianCalendar.GetDaysInMonth(nextYear, nextMonth);
        var nextStart = DateOnly.FromDateTime(PersianCalendar.ToDateTime(
            nextYear,
            nextMonth,
            Math.Min(startDay, daysInNextMonth),
            0,
            0,
            0,
            0));

        return new ReportingPeriodRange(start, nextStart.AddDays(-1));
    }
}
