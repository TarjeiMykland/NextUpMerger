using Jellyfin.Plugin;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace JellyfinNextUpMerger;

/// <summary>
/// Service registration for the NextUp Merger plugin.
/// </summary>
public class PluginServiceRegistration : IPluginServiceRegistration
{
    /// <summary>
    /// Registers the plugin services with the dependency injection container.
    /// </summary>
    /// <param name="serviceCollection">The service collection.</param>
    public void RegisterServices(IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<NextUpMergerService>();
        serviceCollection.AddScoped<HomeScreenService>();
        serviceCollection.AddScoped<NextUpMergerController>();
        serviceCollection.AddScoped<NextUpMergerPlugin>();
    }
}
