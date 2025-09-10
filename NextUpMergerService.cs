using Jellyfin.Data.Entities;
using Jellyfin.Data.Enums;
using Jellyfin.Model;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JellyfinNextUpMerger;

/// <summary>
/// Service that merges Next Up and Continue Watching items.
/// </summary>
public class NextUpMergerService
{
    private readonly ILogger<NextUpMergerService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="NextUpMergerService"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    public NextUpMergerService(ILogger<NextUpMergerService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Merges Next Up and Continue Watching items into a single list.
    /// </summary>
    /// <param name="nextUpItems">The Next Up items.</param>
    /// <param name="continueWatchingItems">The Continue Watching items.</param>
    /// <returns>A merged list of items sorted by last watched date.</returns>
    public async Task<IEnumerable<BaseItem>> MergeItemsAsync(
        IEnumerable<BaseItem> nextUpItems,
        IEnumerable<BaseItem> continueWatchingItems)
    {
        try
        {
            _logger.LogDebug("Starting merge of Next Up and Continue Watching items");

            var mergedItems = new List<BaseItem>();

            // Add Continue Watching items (partially watched episodes)
            if (continueWatchingItems != null)
            {
                mergedItems.AddRange(continueWatchingItems);
                _logger.LogDebug("Added {Count} Continue Watching items", continueWatchingItems.Count());
            }

            // Add Next Up items (next episodes in completed series)
            if (nextUpItems != null)
            {
                mergedItems.AddRange(nextUpItems);
                _logger.LogDebug("Added {Count} Next Up items", nextUpItems.Count());
            }

            // Remove duplicates based on series ID and episode number
            var uniqueItems = RemoveDuplicates(mergedItems);

            // Sort by last watched date (most recent first)
            var sortedItems = uniqueItems
                .OrderByDescending(item => GetLastWatchedDate(item))
                .ThenBy(item => item.SortName);

            _logger.LogDebug("Merged items completed. Total unique items: {Count}", sortedItems.Count());

            return await Task.FromResult(sortedItems);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while merging Next Up and Continue Watching items");
            return Enumerable.Empty<BaseItem>();
        }
    }

    /// <summary>
    /// Removes duplicate items based on series and episode information.
    /// </summary>
    /// <param name="items">The items to deduplicate.</param>
    /// <returns>Deduplicated items.</returns>
    private static IEnumerable<BaseItem> RemoveDuplicates(IEnumerable<BaseItem> items)
    {
        var seen = new HashSet<string>();
        var uniqueItems = new List<BaseItem>();

        foreach (var item in items)
        {
            var key = GetItemKey(item);
            if (seen.Add(key))
            {
                uniqueItems.Add(item);
            }
        }

        return uniqueItems;
    }

    /// <summary>
    /// Gets a unique key for an item to identify duplicates.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns>A unique key string.</returns>
    private static string GetItemKey(BaseItem item)
    {
        // Use series ID and episode number for TV shows, or item ID for movies
        if (item.SeriesId != null)
        {
            return $"{item.SeriesId}_{item.IndexNumber}";
        }

        return item.Id.ToString();
    }

    /// <summary>
    /// Gets the last watched date for an item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns>The last watched date, or DateTime.MinValue if not available.</returns>
    private static DateTime GetLastWatchedDate(BaseItem item)
    {
        // For continue watching items, use the last played date
        if (item.UserData?.LastPlayedDate != null)
        {
            return item.UserData.LastPlayedDate.Value;
        }

        // For next up items, use the date added or created date
        return item.DateCreated ?? DateTime.MinValue;
    }
}
