using MediatR;
using PlayerManagement.Application.Common.Interfaces;
using PlayerManagement.Application.Features.Players.Commands.CreatePlayer;
using PlayerManagement.Contracts.Requests;
using PlayerManagement.Domain.Entities;
using PlayerManagement.Infrastructure.DependencyInjections;
using PlayerManagement.Infrastructure.Persistence.Repositories;
using PlayerManagementAPI.ExceptionHandlers;
using ContractGender = PlayerManagement.Contracts.Enum.Gender;
using DomainGender = PlayerManagement.Domain.Enum.Gender;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.RegisterInfrastructure(builder.Configuration);
builder.Services
    .AddOpenTelemetry()
    .ConfigureResource(resource =>
        resource.AddService(builder.Environment.ApplicationName))
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation();

        if (builder.Environment.IsDevelopment())
        {
            tracing.AddConsoleExporter();
        }
        else
        {
            tracing.AddOtlpExporter();
        }
    })
    .WithMetrics(metrics =>
    {
        metrics.AddAspNetCoreInstrumentation();

        if (!builder.Environment.IsDevelopment())
        {
            metrics.AddOtlpExporter();
        }
    });

builder.Services.AddScoped<IPlayerRepository,PlayerRepository>();
builder.Services.AddMediatR(configuratuion =>
    configuratuion.RegisterServicesFromAssembly(typeof(CreatePlayerCommand).Assembly)
    );
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();



builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields =
        HttpLoggingFields.RequestMethod |
        HttpLoggingFields.RequestPath |
        HttpLoggingFields.ResponseStatusCode |
        HttpLoggingFields.Duration;

    options.CombineLogs = true;
});

var app = builder.Build();
//Middleware starts

app.UseExceptionHandler();
app.UseHttpLogging();

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = healthCheck =>
        healthCheck.Tags.Contains("ready")
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}



app.Logger.LogInformation("PlayerManagement API version 2");

app.MapPost("/players",async (
    CreatePlayerRequest request,
    ISender sender,
    CancellationToken cancelllationToken) =>
{
    var gender = request.Gender switch
    {
        ContractGender.Male => DomainGender.Male,
        ContractGender.Female => DomainGender.Female,
        _ => throw new ArgumentOutOfRangeException(nameof(request.Gender))
    };

    var command = new CreatePlayerCommand(
        request.FirstName,
        request.LastName,
        request.DateOfBirth,
        gender,
        request.Country,
        request.Ranking,
        request.Email,
        request.PhoneNumber,
        request.HeightCm,
        request.WeightKg,
        request.TurnedProfessionalOn);

    var newplayerid = await sender.Send(command);

    return Results.Created($"/players/{newplayerid}", new
    {
        Id = newplayerid
    });

});


app.Run();
