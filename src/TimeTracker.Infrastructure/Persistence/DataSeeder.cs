using Microsoft.EntityFrameworkCore;
using TimeTracker.Domain.Entities;

namespace TimeTracker.Infrastructure.Persistence;

public static class DataSeeder
{
    public static async Task SeedAsync(TimeTrackerDbContext database, CancellationToken cancellationToken = default)
    {
        if (await database.Companies.AnyAsync(cancellationToken))
        {
            return;
        }

        database.Companies.AddRange(
            new Company
            {
                Name = "Tadvin Hesab",
                ReportingPeriodStartDay = 1,
                UsesExternalReporting = true,
                ExternalReportingLabel = "Jira"
            },
            new Company
            {
                Name = "Dade Pardaz Sama",
                ReportingPeriodStartDay = 15,
                UsesExternalReporting = false
            });

        await database.SaveChangesAsync(cancellationToken);
    }
}
