using TimeTracker.Application.Contracts;
using TimeTracker.Domain.Enums;

namespace TimeTracker.Application.Reports;

public sealed class UnreportedReportStrategy : IReportStrategy
{
    public ReportKind Kind => ReportKind.Unreported;

    public ReportDocument Build(ReportContext context)
    {
        var unreported = context.Worklogs.Where(item => item.ReportingStatus == ReportingStatus.Unreported).ToList();
        return new DetailedReportStrategy().Build(context with { Worklogs = unreported }) with
        {
            Kind = Kind,
            Title = $"Unreported worklogs - {context.CompanyName}"
        };
    }
}
