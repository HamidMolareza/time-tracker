using TimeTracker.Application.Contracts;

namespace TimeTracker.Application.Reports;

public interface IReportStrategy
{
    ReportKind Kind { get; }
    ReportDocument Build(ReportContext context);
}
