using Demo.EAV.System.Interfaces;
using Demo.EAV.System.Tests.MockRepositories;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.EAV.System.Tests.Extensions;

/// <summary>
/// Extension methods for registering mock repositories in tests
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers in-memory mock repositories for testing
    /// This replaces database repositories with in-memory implementations
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="replaceExisting">Whether to replace existing registrations</param>
    /// <returns>Service collection for chaining</returns>
    public static IServiceCollection AddMockRepositories(this IServiceCollection services, bool replaceExisting = true)
    {
        if (replaceExisting)
        {
            // Remove existing registrations
            RemoveService<IAdditionalDataStringRepository>(services);
            RemoveService<IAdditionalDataLongRepository>(services);
            RemoveService<IAdditionalDataDecimalRepository>(services);
            RemoveService<IAdditionalDataDateRepository>(services);
        }

        // Register mock implementations
        services.AddSingleton<IAdditionalDataStringRepository, MockRepositories.AdditionalDataStringRepository>();
        services.AddSingleton<IAdditionalDataLongRepository, MockRepositories.AdditionalDataLongRepository>();
        services.AddSingleton<IAdditionalDataDecimalRepository, MockRepositories.AdditionalDataDecimalRepository>();
        services.AddSingleton<IAdditionalDataDateRepository, MockRepositories.AdditionalDataDateRepository>();

        return services;
    }

    private static void RemoveService<T>(IServiceCollection services)
    {
        var descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(T));
        if (descriptor != null)
        {
            services.Remove(descriptor);
        }
    }
}