using ClinicScheduler.Services;
using ClinicScheduler.Endpoints;
using Scalar.AspNetCore;
using ClinicScheduler.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.Configure<SchedulerSettings>
    (builder.Configuration.GetSection("SchedulerSettings"));

// configure the appointment service as a singleton to maintain in-memory state across requests
builder.Services.AddSingleton<IAppointmentService, InMemoryAppointmentService>();

builder.Services.AddScoped<EFAppointmentService>();

// configure the database context for SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// configure the endpoints for clinic
app.MapClinicEndpoints();

app.MapGet("health", () => Results.Ok(new { Status = "Healthy" }))
    .WithTags("System");

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
}
