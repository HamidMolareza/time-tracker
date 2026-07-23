using TimeTracker.Application.Contracts;

namespace TimeTracker.Application.Reports;

public interface IReportExportStrategy
{
    string ContentType { get; }
    string Export(ReportDocument document);
}
