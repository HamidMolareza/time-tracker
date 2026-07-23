using System.Net;
using System.Net.Http.Json;
using TimeTracker.Domain.Enums;

namespace TimeTracker.Api.Tests;

public sealed class WorklogEndpointsTests(TimeTrackerApiFactory factory) : IClassFixture<TimeTrackerApiFactory>
{
    [Fact]
    public async Task GetCompaniesSeedsTheTwoDefaultProfiles()
    {
        var response = await factory.CreateClient().GetAsync("/api/companies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var companies = await response.Content.ReadFromJsonAsync<List<CompanyResponse>>();
        Assert.NotNull(companies);
        Assert.Contains(companies, company => company.Name == "Tadvin Hesab" && company.ReportingPeriodStartDay == 1);
        Assert.Contains(companies, company => company.Name == "Dade Pardaz Sama" && company.ReportingPeriodStartDay == 15);
    }

    [Fact]
    public async Task CreateWorklogRejectsZeroDuration()
    {
        var client = factory.CreateClient();
        var companies = await client.GetFromJsonAsync<List<CompanyResponse>>("/api/companies");
        var request = new
        {
            CompanyId = companies![0].Id,
            WorkDate = new DateOnly(2026, 7, 23),
            TaskTitle = "Invalid duration",
            DurationMinutes = 0,
            Kind = WorklogKind.Ordinary
        };

        var response = await client.PostAsJsonAsync("/api/worklogs", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SettledPeriodRejectsNewWorklogs()
    {
        var client = factory.CreateClient();
        var companies = await client.GetFromJsonAsync<List<CompanyResponse>>("/api/companies");
        var company = Assert.Single(companies!, item => item.Name == "Dade Pardaz Sama");
        var workDate = new DateOnly(2026, 7, 23);
        var validWorklog = new
        {
            CompanyId = company.Id,
            WorkDate = workDate,
            TaskTitle = $"Settlement test {Guid.NewGuid()}",
            DurationMinutes = 60,
            Kind = WorklogKind.Ordinary
        };

        var createResponse = await client.PostAsJsonAsync("/api/worklogs", validWorklog);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var settleResponse = await client.PostAsJsonAsync("/api/periods/settle", new
        {
            CompanyId = company.Id,
            WorkDate = workDate,
            PaidOn = workDate,
            ActualPaidAmount = 100_000m
        });
        Assert.Equal(HttpStatusCode.OK, settleResponse.StatusCode);

        var blockedResponse = await client.PostAsJsonAsync("/api/worklogs", validWorklog);
        Assert.Equal(HttpStatusCode.Conflict, blockedResponse.StatusCode);
    }

    private sealed record CompanyResponse(Guid Id, string Name, int ReportingPeriodStartDay);
}
