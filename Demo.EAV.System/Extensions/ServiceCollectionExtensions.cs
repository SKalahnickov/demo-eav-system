using Demo.EAV.System.BLL.Services;
using Demo.EAV.System.Configuration;
using Demo.EAV.System.DAL.Repositories;
using Demo.EAV.System.Interfaces;

namespace Demo.EAV.System.Extensions;

/// <summary>
/// Extension methods for registering EAV services and repositories
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers EAV system services and PostgreSQL repositories
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="connectionString">PostgreSQL connection string</param>
    /// <returns>Service collection for chaining</returns>
    public static IServiceCollection AddEavSystem(this IServiceCollection services, string connectionString)
    {
        // Configure EAV options with connection string
        services.Configure<EavSystemOptions>(options =>
        {
            options.ConnectionString = connectionString;
        });

        // Register repositories - they will use IOptions<EavSystemOptions>
        services.AddScoped<IAdditionalDataStringRepository, AdditionalDataStringRepository>();
        services.AddScoped<IAdditionalDataLongRepository, AdditionalDataLongRepository>();
        services.AddScoped<IAdditionalDataDecimalRepository, AdditionalDataDecimalRepository>();
        services.AddScoped<IAdditionalDataDateRepository, AdditionalDataDateRepository>();

        // Register business services
        services.AddScoped<AdditionalDataService>();

        return services;
    }

    /// <summary>
    /// Registers EAV system services with configuration section
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration instance</param>
    /// <returns>Service collection for chaining</returns>
    public static IServiceCollection AddEavSystem(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure EAV options from appsettings
        services.Configure<EavSystemOptions>(options =>
        {
            var eavConfig = configuration.GetSection(EavSystemOptions.SectionName);
            eavConfig.Bind(options);
            
            // Get connection string from ConnectionStrings section
            options.ConnectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("DefaultConnection string is required");
        });

        // Register repositories - they will use IOptions<EavSystemOptions>
        services.AddScoped<IAdditionalDataStringRepository, AdditionalDataStringRepository>();
        services.AddScoped<IAdditionalDataLongRepository, AdditionalDataLongRepository>();
        services.AddScoped<IAdditionalDataDecimalRepository, AdditionalDataDecimalRepository>();
        services.AddScoped<IAdditionalDataDateRepository, AdditionalDataDateRepository>();

        // Register business services
        services.AddScoped<AdditionalDataService>();

        return services;
    }

    /// <summary>
    /// Registers only EAV business services without repositories
    /// Useful when repositories are registered separately (e.g., in tests)
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>Service collection for chaining</returns>
    public static IServiceCollection AddEavServices(this IServiceCollection services)
    {
        services.AddScoped<AdditionalDataService>();
        return services;
    }
}