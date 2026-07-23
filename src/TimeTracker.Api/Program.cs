using TimeTracker.Api.Endpoints;
using TimeTracker.Application.Reports;
using TimeTracker.Infrastructure;
using TimeTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Host=localhost;Port=5432;Database=time_tracker;Username=time_tracker;Password=time_tracker";

builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
if (builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<TimeTrackerDbContext>(options => options.UseInMemoryDatabase("time-tracker-tests"));
}
else
{
    builder.Services.AddTimeTrackerInfrastructure(connectionString);
}
builder.Services.AddScoped<IReportStrategy, SummaryReportStrategy>();
builder.Services.AddScoped<IReportStrategy, DetailedReportStrategy>();
builder.Services.AddScoped<IReportStrategy, UnreportedReportStrategy>();
builder.Services.AddScoped<IReportExportStrategy, CsvReportExportStrategy>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<TimeTrackerDbContext>();
    await database.Database.EnsureCreatedAsync();
    await DataSeeder.SeedAsync(database);
}

app.MapTimeTrackerEndpoints();
app.Run();

public partial class Program;
