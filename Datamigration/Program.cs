using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PlayerManagement.Infrastructure.DependencyInjections;
using PlayerManagement.Infrastructure.Persistance;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.RegisterInfrastructure(builder.Configuration);

using var host = builder.Build();
using var scope = host.Services.CreateScope();

var dbContext =
    scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

Console.WriteLine("Applying database migrations...");

var connection = dbContext.Database.GetDbConnection();

Console.WriteLine(
    "Migrating database '{Database}' on '{DataSource}'...",
    connection.Database,
    connection.DataSource);

await dbContext.Database.MigrateAsync();

await dbContext.Database.MigrateAsync();

Console.WriteLine("Database migrations completed successfully.");