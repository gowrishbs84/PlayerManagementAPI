using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PlayerManagement.Infrastructure.Persistance;
using PlayerManagement.Infrastructure.Persistance.Configurations;
namespace PlayerManagement.Infrastructure.DependencyInjections
{
    public static class DependencyInjection
    {
        public static IServiceCollection RegisterInfrastructure (this IServiceCollection services,IConfiguration configuration)
        {
            var connectionString =
       configuration.GetConnectionString(ConnectionStringKeys.PlayerDb)
       ?? throw new InvalidOperationException(
           $"Connection string '{ConnectionStringKeys.PlayerDb}' was not found.");

            services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseNpgsql(configuration.GetConnectionString(ConnectionStringKeys.PlayerDb));
                });

            services
        .AddHealthChecks()
        .AddNpgSql(
            connectionString,
            name: "postgresql",
            tags: ["ready"]);

            return services;
        }
    }
}
