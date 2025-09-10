using Jellyfin.Plugin;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace JellyfinNextUpMerger;

/// <summary>
/// The main plugin class for NextUp Merger.
/// </summary>
public class Plugin : IPlugin
{
    /// <summary>
    /// Gets the plugin instance.
    /// </summary>
    public static Plugin? Instance { get; private set; }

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
    /// Initializes the plugin.
    /// </summary>
    /// <param name="serviceProvider">The service provider.</param>
    public void OnLoad(IServiceProvider serviceProvider)
    {
        Instance = this;
        var logger = serviceProvider.GetRequiredService<ILogger<Plugin>>();
        logger.LogInformation("NextUp Merger plugin loaded successfully");
    }

    /// <summary>
    /// Called when the plugin is unloaded.
    /// </summary>
    public void OnUnload()
    {
        // Cleanup if needed
    }
}
