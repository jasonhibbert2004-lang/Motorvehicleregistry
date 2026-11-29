// Motor Vehicle Fitness System - web service entry point
// Lets another system (the TAJ registration website) check whether a
// vehicle's certificate of fitness is up to date, by chassis number.

using System.Text.Json.Serialization;
using FitnessService.Data;
using FitnessService.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    // Leave empty fields out of the JSON (e.g. no certificateNumber when not found)
    .AddJsonOptions(o => o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull);

// One repository per request; it reads the connection string from appsettings.json
builder.Services.AddScoped<IFitnessRepository, FitnessRepository>();

// Allow the TAJ site to call this service from the browser too (read-only GET)
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().WithMethods("GET")));

var app = builder.Build();

// Safety net: any unexpected error returns a clean JSON message, never a stack trace
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await context.Response.WriteAsJsonAsync(new FitnessStatusResponse
    {
        Found = false,
        Message = "The fitness service hit an unexpected error. Please try again later."
    });
}));

app.UseHttpsRedirection();   // Non-functional requirement: HTTPS only
app.UseCors();

// Home page, so opening the service in a browser shows it is running
app.MapGet("/", () => Results.Ok(new
{
    service = "Motor Vehicle Fitness System",
    status = "running",
    tryThis = "/api/fitness/status?chassis=JTDBR32E720045671"
}));

app.MapControllers();

app.Run();
