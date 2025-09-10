using Microsoft.Extensions.DependencyInjection;

namespace JellyfinNextUpMerger;

/// <summary>
/// Service registration for the NextUp Merger plugin.
/// </summary>
public class PluginServiceRegistration
{
    /// <summary>
    /// Registers the plugin services with the dependency injection container.
    /// </summary>
    /// <param name="serviceCollection">The service collection.</param>
    public void RegisterServices(IServiceCollection serviceCollection)
    {
        // Register the plugin services
        serviceCollection.AddScoped<Plugin>();
        serviceCollection.AddScoped<PluginConfiguration>();
    }
}
