using Jellyfin.Plugin;
using Jellyfin.Data.Entities;
using Jellyfin.Model;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JellyfinNextUpMerger;

/// <summary>
/// Main plugin class that implements the NextUp Merger functionality.
/// </summary>
public class NextUpMergerPlugin : IPlugin, IPluginServiceRegistration
{
    private readonly ILogger<NextUpMergerPlugin> _logger;
    private readonly HomeScreenService _homeScreenService;

    /// <summary>
    /// Gets the plugin instance.
    /// </summary>
    public static NextUpMergerPlugin? Instance { get; private set; }

    /// <summary>
    /// Gets the plugin name.
    /// </summary>
    public string Name => "NextUp Merger";

    /// <summary>
    /// Gets the plugin description.
    /// </summary>
    public string Description => "Merges the Next Up and Continue Watching sections into a single Continue Watching row";

    /// <summary>
    /// Gets the plugin version.
    /// </summary>
    public string Version => "1.0.0";

    /// <summary>
    /// Gets the plugin ID.
    /// </summary>
    public Guid Id => Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");

    /// <summary>
    /// Initializes a new instance of the <see cref="NextUpMergerPlugin"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="homeScreenService">The home screen service.</param>
    public NextUpMergerPlugin(ILogger<NextUpMergerPlugin> logger, HomeScreenService homeScreenService)
    {
        _logger = logger;
        _homeScreenService = homeScreenService;
    }

    /// <summary>
    /// Initializes the plugin.
    /// </summary>
    /// <param name="serviceProvider">The service provider.</param>
    public void OnLoad(IServiceProvider serviceProvider)
    {
        Instance = this;
        _logger.LogInformation("NextUp Merger plugin loaded successfully");
    }

    /// <summary>
    /// Called when the plugin is unloaded.
    /// </summary>
    public void OnUnload()
    {
        _logger.LogInformation("NextUp Merger plugin unloaded");
    }

    /// <summary>
    /// Registers the plugin services with the dependency injection container.
    /// </summary>
    /// <param name="serviceCollection">The service collection.</param>
    public void RegisterServices(IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<NextUpMergerService>();
        serviceCollection.AddScoped<HomeScreenService>();
        serviceCollection.AddScoped<NextUpMergerController>();
    }

    /// <summary>
    /// Gets the merged continue watching section for a user.
    /// </summary>
    /// <param name="user">The user.</param>
    /// <param name="limit">The maximum number of items to return.</param>
    /// <returns>A home screen section with merged continue watching items.</returns>
    public async Task<HomeSection> GetMergedContinueWatchingSectionAsync(User user, int limit = 50)
    {
        try
        {
            return await _homeScreenService.GetMergedContinueWatchingSectionAsync(user, limit);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting merged continue watching section for user {UserId}", user.Id);
            throw;
        }
    }
}
