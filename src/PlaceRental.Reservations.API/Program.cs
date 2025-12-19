using PlaceRental.Reservations.Infrastructure;
using PlaceRental.Reservations.Application;
using PlaceRental.Reservations.API.Consumers;
using Asp.Versioning;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;
using HealthChecks.UI.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddInfrastructure()
    .AddApplication();

builder.Services.AddHealthChecks()
    .AddSqlServer(builder.Configuration.GetConnectionString("PlaceRentalCs"),
        healthQuery: "select 1", name: "SQL Server", failureStatus: HealthStatus.Unhealthy,
        tags: ["Users", "Database"])
    .AddMongoDb("mongodb://localhost:27017", name: "MongoDB", failureStatus: HealthStatus.Unhealthy,
        tags: ["Reservations", "Database"]);

builder.Services.AddHealthChecksUI(o =>
{
    o.SetEvaluationTimeInSeconds(7);
    o.MaximumHistoryEntriesPerEndpoint(100);
    o.SetApiMaxActiveRequests(1);
    o.AddHealthCheckEndpoint("Reservations API", "/api/health");
})
.AddInMemoryStorage();

builder.Services.AddApiVersioning(o =>
{
    o.DefaultApiVersion = new ApiVersion(1);
    o.ReportApiVersions = true;
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("x-api-version"),
        new QueryStringApiVersionReader("version"));
}).AddApiExplorer(o =>
{
    o.GroupNameFormat = ("'v'V");
    o.SubstituteApiVersionInUrl = true;
});

builder.Services.AddHostedService<PlaceUpdatedConsumer>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapHealthChecks("/api/health", new HealthCheckOptions()
{
    Predicate = _ => true,
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.UseHealthChecksUI(delegate (Options options)
{
    options.UIPath = "/healthcheck-ui";
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
