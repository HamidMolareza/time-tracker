using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TimeTracker.Api.Models;
using TimeTracker.Application.Contracts;
using TimeTracker.Application.Reports;
using TimeTracker.Domain.Entities;
using TimeTracker.Domain.Enums;
using TimeTracker.Domain.Services;
using TimeTracker.Infrastructure.Persistence;

namespace TimeTracker.Api.Endpoints;

public static class TimeTrackerEndpoints
{
    private static readonly TimeZoneInfo TehranTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tehran");

    public static RouteGroupBuilder MapTimeTrackerEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");
        api.MapGet("/health", () => Results.Ok(new { status = "ok" }));

        api.MapGet("/companies", GetCompaniesAsync);
        api.MapPost("/companies", CreateCompanyAsync);
        api.MapPut("/companies/{companyId:guid}", UpdateCompanyAsync);
        api.MapPut("/companies/{companyId:guid}/rate", SetRateAsync);

        api.MapGet("/worklogs", GetWorklogsAsync);
        api.MapPost("/worklogs", CreateWorklogAsync);
        api.MapPut("/worklogs/{worklogId:guid}", UpdateWorklogAsync);
        api.MapDelete("/worklogs/{worklogId:guid}", DeleteWorklogAsync);
        api.MapPost("/worklogs/mark-reported", MarkReportedAsync);

        api.MapGet("/dashboard", GetDashboardAsync);
        api.MapPost("/periods/settle", SettlePeriodAsync);
        api.MapPost("/periods/{periodId:guid}/reopen", ReopenPeriodAsync);

        api.MapGet("/reports", GetReportAsync);
        api.MapGet("/reports/csv", ExportReportAsync);
        return api;
    }

    private static async Task<IResult> GetCompaniesAsync(TimeTrackerDbContext database, CancellationToken cancellationToken)
    {
        var companies = await database.Companies
            .Include(company => company.RateVersions)
            .OrderBy(company => company.Name)
            .ToListAsync(cancellationToken);

        return Results.Ok(companies.Select(company => new
        {
            company.Id,
            company.Name,
            company.ReportingPeriodStartDay,
            company.UsesExternalReporting,
            company.ExternalReportingLabel,
            company.IsActive,
            Rate = company.RateVersions.OrderByDescending(rate => rate.EffectivePeriodStart).Select(rate => new
            {
                rate.OrdinaryHourlyRate,
                rate.OvertimeMultiplier,
                rate.EffectivePeriodStart
            }).FirstOrDefault()
        }));
    }

    private static async Task<IResult> CreateCompanyAsync(CreateCompanyRequest request, TimeTrackerDbContext database, CancellationToken cancellationToken)
    {
        var error = ValidateCompany(request.Name, request.ReportingPeriodStartDay, request.OrdinaryHourlyRate, request.OvertimeMultiplier);
        if (error is not null)
        {
            return Results.ValidationProblem(error);
        }

        var company = new Company
        {
            Name = request.Name.Trim(),
            ReportingPeriodStartDay = request.ReportingPeriodStartDay,
            UsesExternalReporting = request.UsesExternalReporting,
            ExternalReportingLabel = TrimOrNull(request.ExternalReportingLabel)
        };
        var range = ReportingPeriodCalculator.Calculate(TodayInTehran(), company.ReportingPeriodStartDay);
        company.RateVersions.Add(new CompensationRateVersion
        {
            EffectivePeriodStart = range.StartDate,
            OrdinaryHourlyRate = request.OrdinaryHourlyRate,
            OvertimeMultiplier = request.OvertimeMultiplier
        });

        database.Companies.Add(company);
        await database.SaveChangesAsync(cancellationToken);
        return Results.Created($"/api/companies/{company.Id}", new { company.Id });
    }

    private static async Task<IResult> UpdateCompanyAsync(Guid companyId, UpdateCompanyRequest request, TimeTrackerDbContext database, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.ReportingPeriodStartDay is < 1 or > 31)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["company"] = ["A name and a reporting-period start day between 1 and 31 are required."]
            });
        }

        var company = await database.Companies.FindAsync([companyId], cancellationToken);
        if (company is null)
        {
            return Results.NotFound();
        }

        company.Name = request.Name.Trim();
        company.ReportingPeriodStartDay = request.ReportingPeriodStartDay;
        company.UsesExternalReporting = request.UsesExternalReporting;
        company.ExternalReportingLabel = TrimOrNull(request.ExternalReportingLabel);
        company.IsActive = request.IsActive;
        await database.SaveChangesAsync(cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> SetRateAsync(Guid companyId, SetRateRequest request, TimeTrackerDbContext database, CancellationToken cancellationToken)
    {
        if (request.OrdinaryHourlyRate < 0 || request.OvertimeMultiplier <= 0)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["rate"] = ["The ordinary rate must be non-negative and the overtime multiplier must be positive."]
            });
        }

        var company = await database.Companies.FindAsync([companyId], cancellationToken);
        if (company is null)
        {
            return Results.NotFound();
        }

        var currentRange = ReportingPeriodCalculator.Calculate(TodayInTehran(), company.ReportingPeriodStartDay);
        var currentPeriod = await database.ReportingPeriods.SingleOrDefaultAsync(
            period => period.CompanyId == companyId && period.StartDate == currentRange.StartDate,
            cancellationToken);
        if (currentPeriod?.Status == ReportingPeriodStatus.Settled)
        {
            return Results.Conflict(new { message = "The active period is settled. Reopen it before changing its rate." });
        }

        var version = await database.CompensationRateVersions.SingleOrDefaultAsync(
            rate => rate.CompanyId == companyId && rate.EffectivePeriodStart == currentRange.StartDate,
            cancellationToken);
        if (version is null)
        {
            database.CompensationRateVersions.Add(new CompensationRateVersion
            {
                CompanyId = companyId,
                EffectivePeriodStart = currentRange.StartDate,
                OrdinaryHourlyRate = request.OrdinaryHourlyRate,
                OvertimeMultiplier = request.OvertimeMultiplier
            });
        }
        else
        {
            version.OrdinaryHourlyRate = request.OrdinaryHourlyRate;
            version.OvertimeMultiplier = request.OvertimeMultiplier;
        }

        await database.SaveChangesAsync(cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> GetWorklogsAsync(
        Guid? companyId,
        DateOnly? from,
        DateOnly? to,
        ReportingStatus? reportingStatus,
        TimeTrackerDbContext database,
        CancellationToken cancellationToken)
    {
        var query = database.Worklogs.AsNoTracking().Include(worklog => worklog.Company).AsQueryable();
        if (companyId.HasValue)
        {
            query = query.Where(worklog => worklog.CompanyId == companyId.Value);
        }

        if (from.HasValue)
        {
            query = query.Where(worklog => worklog.WorkDate >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(worklog => worklog.WorkDate <= to.Value);
        }

        if (reportingStatus.HasValue)
        {
            query = query.Where(worklog => worklog.ReportingStatus == reportingStatus.Value);
        }

        var worklogs = await query.OrderByDescending(worklog => worklog.WorkDate).ThenByDescending(worklog => worklog.CreatedAtUtc).ToListAsync(cancellationToken);
        var rates = await database.CompensationRateVersions.AsNoTracking().ToListAsync(cancellationToken);
        return Results.Ok(worklogs.Select(worklog => ToWorklogResponse(worklog, rates)));
    }

    private static async Task<IResult> CreateWorklogAsync(SaveWorklogRequest request, TimeTrackerDbContext database, CancellationToken cancellationToken)
    {
        var error = await ValidateWorklogAsync(request, database, cancellationToken);
        if (error is not null)
        {
            return error;
        }

        database.Worklogs.Add(new Worklog
        {
            CompanyId = request.CompanyId,
            WorkDate = request.WorkDate,
            TaskTitle = request.TaskTitle.Trim(),
            ExternalTaskId = TrimOrNull(request.ExternalTaskId),
            DurationMinutes = request.DurationMinutes,
            Kind = request.Kind,
            Note = TrimOrNull(request.Note)
        });
        await database.SaveChangesAsync(cancellationToken);
        return Results.Created("/api/worklogs", null);
    }

    private static async Task<IResult> UpdateWorklogAsync(Guid worklogId, SaveWorklogRequest request, TimeTrackerDbContext database, CancellationToken cancellationToken)
    {
        var worklog = await database.Worklogs.FindAsync([worklogId], cancellationToken);
        if (worklog is null)
        {
            return Results.NotFound();
        }

        if (await IsSettledAsync(worklog.CompanyId, worklog.WorkDate, database, cancellationToken))
        {
            return Results.Conflict(new { message = "A settled worklog cannot be edited." });
        }

        var error = await ValidateWorklogAsync(request, database, cancellationToken);
        if (error is not null)
        {
            return error;
        }

        worklog.CompanyId = request.CompanyId;
        worklog.WorkDate = request.WorkDate;
        worklog.TaskTitle = request.TaskTitle.Trim();
        worklog.ExternalTaskId = TrimOrNull(request.ExternalTaskId);
        worklog.DurationMinutes = request.DurationMinutes;
        worklog.Kind = request.Kind;
        worklog.Note = TrimOrNull(request.Note);
        worklog.ReportingStatus = ReportingStatus.Unreported;
        worklog.ReportedAtUtc = null;
        worklog.ReportReference = null;
        worklog.UpdatedAtUtc = DateTime.UtcNow;
        await database.SaveChangesAsync(cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> DeleteWorklogAsync(Guid worklogId, TimeTrackerDbContext database, CancellationToken cancellationToken)
    {
        var worklog = await database.Worklogs.FindAsync([worklogId], cancellationToken);
        if (worklog is null)
        {
            return Results.NotFound();
        }

        if (await IsSettledAsync(worklog.CompanyId, worklog.WorkDate, database, cancellationToken))
        {
            return Results.Conflict(new { message = "A settled worklog cannot be deleted." });
        }

        database.Worklogs.Remove(worklog);
        await database.SaveChangesAsync(cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> MarkReportedAsync(MarkReportedRequest request, TimeTrackerDbContext database, CancellationToken cancellationToken)
    {
        if (request.WorklogIds.Count == 0)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["worklogIds"] = ["At least one worklog is required."] });
        }

        var worklogs = await database.Worklogs.Where(worklog => request.WorklogIds.Contains(worklog.Id)).ToListAsync(cancellationToken);
        if (worklogs.Count != request.WorklogIds.Count)
        {
            return Results.Conflict(new { message = "Missing or settled worklogs cannot be marked as reported." });
        }

        foreach (var worklog in worklogs)
        {
            if (await IsSettledAsync(worklog.CompanyId, worklog.WorkDate, database, cancellationToken))
            {
                return Results.Conflict(new { message = "Missing or settled worklogs cannot be marked as reported." });
            }
        }

        var reportedAt = DateTime.UtcNow;
        foreach (var worklog in worklogs)
        {
            worklog.ReportingStatus = ReportingStatus.Reported;
            worklog.ReportedAtUtc = reportedAt;
            worklog.ReportReference = TrimOrNull(request.Reference);
            worklog.UpdatedAtUtc = reportedAt;
        }

        await database.SaveChangesAsync(cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> GetDashboardAsync(Guid? companyId, DateOnly? referenceDate, TimeTrackerDbContext database, CancellationToken cancellationToken)
    {
        var date = referenceDate ?? TodayInTehran();
        var companies = await database.Companies
            .Where(company => company.IsActive && (!companyId.HasValue || company.Id == companyId.Value))
            .Include(company => company.RateVersions)
            .ToListAsync(cancellationToken);
        var summaries = new List<object>();

        foreach (var company in companies)
        {
            var range = ReportingPeriodCalculator.Calculate(date, company.ReportingPeriodStartDay);
            var worklogs = await database.Worklogs.AsNoTracking()
                .Where(worklog => worklog.CompanyId == company.Id && worklog.WorkDate >= range.StartDate && worklog.WorkDate <= range.EndDate)
                .ToListAsync(cancellationToken);
            var period = await database.ReportingPeriods.AsNoTracking()
                .Include(item => item.Settlement)
                .SingleOrDefaultAsync(item => item.CompanyId == company.Id && item.StartDate == range.StartDate, cancellationToken);
            var reportWorklogs = worklogs.Select(worklog => ToReportWorklog(worklog, company.RateVersions, company.ReportingPeriodStartDay)).ToList();
            summaries.Add(new
            {
                company.Id,
                company.Name,
                range.StartDate,
                range.EndDate,
                TotalMinutes = reportWorklogs.Sum(item => item.DurationMinutes),
                OrdinaryMinutes = reportWorklogs.Where(item => item.Kind == WorklogKind.Ordinary).Sum(item => item.DurationMinutes),
                OvertimeMinutes = reportWorklogs.Where(item => item.Kind == WorklogKind.Overtime).Sum(item => item.DurationMinutes),
                EstimatedPay = reportWorklogs.Sum(item => item.EstimatedPay),
                UnreportedCount = reportWorklogs.Count(item => item.ReportingStatus == ReportingStatus.Unreported),
                Status = period?.Status.ToString() ?? ReportingPeriodStatus.Open.ToString(),
                ActualPaidAmount = period?.Settlement?.ActualPaidAmount,
                PaidOn = period?.Settlement?.PaidOn
            });
        }

        return Results.Ok(new { ReferenceDate = date, Companies = summaries });
    }

    private static async Task<IResult> SettlePeriodAsync(SettlePeriodRequest request, TimeTrackerDbContext database, CancellationToken cancellationToken)
    {
        var company = await database.Companies.Include(item => item.RateVersions).SingleOrDefaultAsync(item => item.Id == request.CompanyId, cancellationToken);
        if (company is null)
        {
            return Results.NotFound();
        }

        var range = ReportingPeriodCalculator.Calculate(request.WorkDate, company.ReportingPeriodStartDay);
        var period = await database.ReportingPeriods.Include(item => item.Settlement).SingleOrDefaultAsync(
            item => item.CompanyId == request.CompanyId && item.StartDate == range.StartDate,
            cancellationToken);
        if (period?.Status == ReportingPeriodStatus.Settled)
        {
            return Results.Conflict(new { message = "The reporting period is already settled." });
        }

        if (period is null)
        {
            period = new ReportingPeriod
            {
                CompanyId = request.CompanyId,
                StartDate = range.StartDate,
                EndDate = range.EndDate
            };
            database.ReportingPeriods.Add(period);
        }

        var worklogs = await database.Worklogs.Where(item => item.CompanyId == request.CompanyId && item.WorkDate >= range.StartDate && item.WorkDate <= range.EndDate).ToListAsync(cancellationToken);
        var estimated = worklogs.Sum(worklog => ToReportWorklog(worklog, company.RateVersions, company.ReportingPeriodStartDay).EstimatedPay);
        var settledAt = DateTime.UtcNow;
        foreach (var worklog in worklogs)
        {
            worklog.ReportingStatus = ReportingStatus.Reported;
            worklog.ReportedAtUtc ??= settledAt;
        }

        period.Status = ReportingPeriodStatus.Settled;
        period.Settlement = new PayrollSettlement
        {
            EstimatedAmount = estimated,
            ActualPaidAmount = request.ActualPaidAmount ?? estimated,
            PaidOn = request.PaidOn,
            Note = TrimOrNull(request.Note)
        };
        await database.SaveChangesAsync(cancellationToken);
        return Results.Ok(new { period.Id, EstimatedAmount = estimated, ActualPaidAmount = request.ActualPaidAmount ?? estimated });
    }

    private static async Task<IResult> ReopenPeriodAsync(Guid periodId, TimeTrackerDbContext database, CancellationToken cancellationToken)
    {
        var period = await database.ReportingPeriods.Include(item => item.Settlement).SingleOrDefaultAsync(item => item.Id == periodId, cancellationToken);
        if (period is null)
        {
            return Results.NotFound();
        }

        if (period.Settlement is not null)
        {
            database.PayrollSettlements.Remove(period.Settlement);
        }

        period.Status = ReportingPeriodStatus.Open;
        await database.SaveChangesAsync(cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> GetReportAsync(Guid companyId, DateOnly from, DateOnly to, ReportKind kind, TimeTrackerDbContext database, IEnumerable<IReportStrategy> strategies, CancellationToken cancellationToken)
    {
        var document = await BuildReportAsync(companyId, from, to, kind, database, strategies, cancellationToken);
        return document is null ? Results.NotFound() : Results.Ok(document);
    }

    private static async Task<IResult> ExportReportAsync(Guid companyId, DateOnly from, DateOnly to, ReportKind kind, TimeTrackerDbContext database, IEnumerable<IReportStrategy> strategies, IReportExportStrategy exporter, CancellationToken cancellationToken)
    {
        var document = await BuildReportAsync(companyId, from, to, kind, database, strategies, cancellationToken);
        return document is null
            ? Results.NotFound()
            : Results.File(System.Text.Encoding.UTF8.GetBytes(exporter.Export(document)), exporter.ContentType, $"time-tracker-{kind.ToString().ToLowerInvariant()}.csv");
    }

    private static async Task<ReportDocument?> BuildReportAsync(Guid companyId, DateOnly from, DateOnly to, ReportKind kind, TimeTrackerDbContext database, IEnumerable<IReportStrategy> strategies, CancellationToken cancellationToken)
    {
        if (from > to)
        {
            return null;
        }

        var company = await database.Companies.Include(item => item.RateVersions).SingleOrDefaultAsync(item => item.Id == companyId, cancellationToken);
        if (company is null)
        {
            return null;
        }

        var worklogs = await database.Worklogs.AsNoTracking()
            .Where(item => item.CompanyId == companyId && item.WorkDate >= from && item.WorkDate <= to)
            .ToListAsync(cancellationToken);
        var strategy = strategies.SingleOrDefault(item => item.Kind == kind);
        return strategy?.Build(new ReportContext(company.Name, from, to, worklogs.Select(worklog => ToReportWorklog(worklog, company.RateVersions, company.ReportingPeriodStartDay)).ToList()));
    }

    private static async Task<IResult?> ValidateWorklogAsync(SaveWorklogRequest request, TimeTrackerDbContext database, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.TaskTitle) || request.DurationMinutes is < 1 or > 1_440)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["worklog"] = ["A task title and a duration between 1 and 1440 minutes are required."]
            });
        }

        var company = await database.Companies.FindAsync([request.CompanyId], cancellationToken);
        if (company is null || !company.IsActive)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["companyId"] = ["An active company is required."] });
        }

        if (await IsSettledAsync(request.CompanyId, request.WorkDate, database, cancellationToken))
        {
            return Results.Conflict(new { message = "Worklogs cannot be added to a settled period." });
        }

        return null;
    }

    private static async Task<bool> IsSettledAsync(Guid companyId, DateOnly date, TimeTrackerDbContext database, CancellationToken cancellationToken) =>
        await database.ReportingPeriods.AnyAsync(period => period.CompanyId == companyId && period.Status == ReportingPeriodStatus.Settled && period.StartDate <= date && period.EndDate >= date, cancellationToken);

    private static object ToWorklogResponse(Worklog worklog, IEnumerable<CompensationRateVersion> rates) => new
    {
        worklog.Id,
        worklog.CompanyId,
        CompanyName = worklog.Company?.Name,
        worklog.WorkDate,
        worklog.TaskTitle,
        worklog.ExternalTaskId,
        worklog.DurationMinutes,
        worklog.Kind,
        worklog.Note,
        worklog.ReportingStatus,
        worklog.ReportedAtUtc,
        worklog.ReportReference,
        EstimatedPay = ToReportWorklog(worklog, rates, worklog.Company?.ReportingPeriodStartDay ?? 1).EstimatedPay
    };

    private static ReportWorklog ToReportWorklog(Worklog worklog, IEnumerable<CompensationRateVersion> rates, int reportingPeriodStartDay)
    {
        var range = ReportingPeriodCalculator.Calculate(worklog.WorkDate, reportingPeriodStartDay);
        var rate = rates.Where(item => item.CompanyId == worklog.CompanyId && item.EffectivePeriodStart <= range.StartDate)
            .OrderByDescending(item => item.EffectivePeriodStart)
            .FirstOrDefault();
        var ordinaryRate = rate?.OrdinaryHourlyRate ?? 0m;
        var overtimeMultiplier = rate?.OvertimeMultiplier ?? 1.40m;
        return new ReportWorklog(
            worklog.Id,
            worklog.WorkDate,
            worklog.TaskTitle,
            worklog.ExternalTaskId,
            worklog.DurationMinutes,
            worklog.Kind,
            worklog.Note,
            worklog.ReportingStatus,
            PayCalculator.Calculate(ordinaryRate, overtimeMultiplier, worklog.DurationMinutes, worklog.Kind));
    }

    private static Dictionary<string, string[]>? ValidateCompany(string name, int startDay, decimal hourlyRate, decimal overtimeMultiplier)
    {
        if (!string.IsNullOrWhiteSpace(name) && startDay is >= 1 and <= 31 && hourlyRate >= 0 && overtimeMultiplier > 0)
        {
            return null;
        }

        return new Dictionary<string, string[]>
        {
            ["company"] = ["A name, valid start day, non-negative hourly rate, and positive overtime multiplier are required."]
        };
    }

    private static DateOnly TodayInTehran() => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TehranTimeZone));

    private static string? TrimOrNull(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
