using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TimeTracker.Infrastructure.Persistence;

namespace TimeTracker.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTimeTrackerInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TimeTrackerDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }
}
