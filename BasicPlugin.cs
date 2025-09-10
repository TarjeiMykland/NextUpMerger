using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JellyfinNextUpMerger;

/// <summary>
/// Basic plugin class for NextUp Merger.
/// This is a simplified version that can build without Jellyfin-specific dependencies.
/// </summary>
public class BasicPlugin
{
    private readonly ILogger<BasicPlugin> _logger;

    /// <summary>
    /// Gets the plugin instance.
    /// </summary>
    public static BasicPlugin? Instance { get; private set; }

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
    /// Initializes a new instance of the <see cref="BasicPlugin"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    public BasicPlugin(ILogger<BasicPlugin> logger)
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

    /// <summary>
    /// Merges two lists of items (simplified version).
    /// </summary>
    /// <param name="nextUpItems">Next Up items.</param>
    /// <param name="continueWatchingItems">Continue Watching items.</param>
    /// <returns>Merged list of items.</returns>
    public async Task<List<object>> MergeItemsAsync(List<object> nextUpItems, List<object> continueWatchingItems)
    {
        try
        {
            _logger.LogDebug("Starting merge of Next Up and Continue Watching items");

            var mergedItems = new List<object>();

            // Add Continue Watching items (partially watched episodes)
            if (continueWatchingItems != null)
            {
                mergedItems.AddRange(continueWatchingItems);
                _logger.LogDebug("Added {Count} Continue Watching items", continueWatchingItems.Count);
            }

            // Add Next Up items (next episodes in completed series)
            if (nextUpItems != null)
            {
                mergedItems.AddRange(nextUpItems);
                _logger.LogDebug("Added {Count} Next Up items", nextUpItems.Count);
            }

            // Remove duplicates based on simple equality
            var uniqueItems = new List<object>();
            var seen = new HashSet<object>();

            foreach (var item in mergedItems)
            {
                if (seen.Add(item))
                {
                    uniqueItems.Add(item);
                }
            }

            _logger.LogDebug("Merged items completed. Total unique items: {Count}", uniqueItems.Count);

            return await Task.FromResult(uniqueItems);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while merging Next Up and Continue Watching items");
            return new List<object>();
        }
    }
}
