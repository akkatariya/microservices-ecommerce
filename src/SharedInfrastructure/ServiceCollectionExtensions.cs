using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SharedInfrastructure.Authentication;
using SharedInfrastructure.HealthChecks;
using SharedInfrastructure.Logging;
using SharedInfrastructure.Middleware;
using SharedInfrastructure.Resilience;

namespace SharedInfrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSharedInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string serviceName,
        string? connectionString = null,
        bool includeAuthentication = true)
    {
        // Add structured logging
        services.AddStructuredLogging(configuration, serviceName);

        // Add health checks
        services.AddCustomHealthChecks(connectionString ?? "");

        // Add resilience patterns
        services.AddResiliencePatterns();

        // Add JWT authentication if required
        if (includeAuthentication)
        {
            services.AddJwtAuthentication(configuration);
        }

        // Add CORS
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        return services;
    }

    public static WebApplication UseSharedInfrastructure(this WebApplication app)
    {
        // Global exception handling
        app.UseMiddleware<GlobalExceptionMiddleware>();

        // Health checks
        app.UseCustomHealthChecks();

        // CORS
        app.UseCors("AllowAll");

        // Authentication & Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }

    public static IHostBuilder UseSharedLogging(this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseStructuredLogging();
    }
}