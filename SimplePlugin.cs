using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;

namespace JellyfinNextUpMerger;

/// <summary>
/// Simple plugin class for NextUp Merger.
/// </summary>
public class SimplePlugin
{
    private readonly ILogger<SimplePlugin> _logger;

    /// <summary>
    /// Gets the plugin instance.
    /// </summary>
    public static SimplePlugin? Instance { get; private set; }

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
    /// Initializes a new instance of the <see cref="SimplePlugin"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    public SimplePlugin(ILogger<SimplePlugin> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Initializes the plugin.
    /// </summary>
    public void OnLoad()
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
}
