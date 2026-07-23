using TimeTracker.Domain.Enums;

namespace TimeTracker.Api.Models;

public sealed record CreateCompanyRequest(
    string Name,
    int ReportingPeriodStartDay,
    bool UsesExternalReporting,
    string? ExternalReportingLabel,
    decimal OrdinaryHourlyRate,
    decimal OvertimeMultiplier = 1.40m);

public sealed record UpdateCompanyRequest(
    string Name,
    int ReportingPeriodStartDay,
    bool UsesExternalReporting,
    string? ExternalReportingLabel,
    bool IsActive);

public sealed record SetRateRequest(decimal OrdinaryHourlyRate, decimal OvertimeMultiplier = 1.40m);

public sealed record SaveWorklogRequest(
    Guid CompanyId,
    DateOnly WorkDate,
    string TaskTitle,
    string? ExternalTaskId,
    int DurationMinutes,
    WorklogKind Kind,
    string? Note);

public sealed record MarkReportedRequest(IReadOnlyList<Guid> WorklogIds, string? Reference);

public sealed record SettlePeriodRequest(
    Guid CompanyId,
    DateOnly WorkDate,
    decimal? ActualPaidAmount,
    DateOnly PaidOn,
    string? Note);
