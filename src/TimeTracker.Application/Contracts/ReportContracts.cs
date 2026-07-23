using TimeTracker.Domain.Enums;

namespace TimeTracker.Application.Contracts;

public enum ReportKind
{
    Summary,
    Detailed,
    Unreported
}

public sealed record ReportWorklog(
    Guid Id,
    DateOnly WorkDate,
    string TaskTitle,
    string? ExternalTaskId,
    int DurationMinutes,
    WorklogKind Kind,
    string? Note,
    ReportingStatus ReportingStatus,
    decimal EstimatedPay);

public sealed record ReportContext(
    string CompanyName,
    DateOnly StartDate,
    DateOnly EndDate,
    IReadOnlyList<ReportWorklog> Worklogs);

public sealed record ReportRow(IReadOnlyDictionary<string, string> Values);

public sealed record ReportDocument(
    ReportKind Kind,
    string Title,
    IReadOnlyList<string> Columns,
    IReadOnlyList<ReportRow> Rows,
    int TotalMinutes,
    decimal TotalEstimatedPay);
