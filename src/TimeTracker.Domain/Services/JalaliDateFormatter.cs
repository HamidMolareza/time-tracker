using System.Globalization;

namespace TimeTracker.Domain.Services;

public static class JalaliDateFormatter
{
    private static readonly PersianCalendar PersianCalendar = new();

    public static string Format(DateOnly date)
    {
        var gregorianDate = date.ToDateTime(TimeOnly.MinValue);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{PersianCalendar.GetYear(gregorianDate):0000}/{PersianCalendar.GetMonth(gregorianDate):00}/{PersianCalendar.GetDayOfMonth(gregorianDate):00}");
    }
}
