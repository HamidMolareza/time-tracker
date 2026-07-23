using TimeTracker.Application.Contracts;
using System.Globalization;

namespace TimeTracker.Application.Reports;

public sealed class SummaryReportStrategy : IReportStrategy
{
    public ReportKind Kind => ReportKind.Summary;

    public ReportDocument Build(ReportContext context)
    {
        var rows = context.Worklogs
            .GroupBy(worklog => new { worklog.ExternalTaskId, worklog.TaskTitle })
            .OrderBy(group => group.Key.ExternalTaskId)
            .ThenBy(group => group.Key.TaskTitle)
            .Select(group => new ReportRow(new Dictionary<string, string>
            {
                ["taskId"] = group.Key.ExternalTaskId ?? string.Empty,
                ["taskTitle"] = group.Key.TaskTitle,
                ["ordinaryMinutes"] = group.Where(item => item.Kind == TimeTracker.Domain.Enums.WorklogKind.Ordinary).Sum(item => item.DurationMinutes).ToString(CultureInfo.InvariantCulture),
                ["overtimeMinutes"] = group.Where(item => item.Kind == TimeTracker.Domain.Enums.WorklogKind.Overtime).Sum(item => item.DurationMinutes).ToString(CultureInfo.InvariantCulture),
                ["totalMinutes"] = group.Sum(item => item.DurationMinutes).ToString(CultureInfo.InvariantCulture),
                ["estimatedPay"] = group.Sum(item => item.EstimatedPay).ToString("0.00", CultureInfo.InvariantCulture)
            }))
            .ToList();

        return new ReportDocument(
            Kind,
            $"Summary report - {context.CompanyName}",
            ["taskId", "taskTitle", "ordinaryMinutes", "overtimeMinutes", "totalMinutes", "estimatedPay"],
            rows,
            context.Worklogs.Sum(item => item.DurationMinutes),
            context.Worklogs.Sum(item => item.EstimatedPay));
    }
}
