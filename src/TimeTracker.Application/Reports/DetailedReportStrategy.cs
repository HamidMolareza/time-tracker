using TimeTracker.Application.Contracts;
using TimeTracker.Domain.Services;

namespace TimeTracker.Application.Reports;

public sealed class DetailedReportStrategy : IReportStrategy
{
    public ReportKind Kind => ReportKind.Detailed;

    public ReportDocument Build(ReportContext context)
    {
        var rows = context.Worklogs
            .OrderBy(item => item.WorkDate)
            .ThenBy(item => item.TaskTitle)
            .Select(item => new ReportRow(new Dictionary<string, string>
            {
                ["date"] = JalaliDateFormatter.Format(item.WorkDate),
                ["taskId"] = item.ExternalTaskId ?? string.Empty,
                ["taskTitle"] = item.TaskTitle,
                ["kind"] = item.Kind.ToString(),
                ["minutes"] = item.DurationMinutes.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["note"] = item.Note ?? string.Empty,
                ["reported"] = item.ReportingStatus.ToString(),
                ["estimatedPay"] = item.EstimatedPay.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
            }))
            .ToList();

        return new ReportDocument(
            Kind,
            $"Detailed report - {context.CompanyName}",
            ["date", "taskId", "taskTitle", "kind", "minutes", "note", "reported", "estimatedPay"],
            rows,
            context.Worklogs.Sum(item => item.DurationMinutes),
            context.Worklogs.Sum(item => item.EstimatedPay));
    }
}
