using Jellyfin.Plugin;
using System;

namespace JellyfinNextUpMerger;

/// <summary>
/// Configuration class for the NextUp Merger plugin.
/// </summary>
public class NextUpMergerConfiguration : IPluginConfiguration
{
    /// <summary>
    /// Gets or sets a value indicating whether the plugin is enabled.
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the maximum number of items to display in the merged section.
    /// </summary>
    public int MaxItems { get; set; } = 50;

    /// <summary>
    /// Gets or sets a value indicating whether to show Next Up items first.
    /// </summary>
    public bool ShowNextUpFirst { get; set; } = false;

    /// <summary>
    /// Gets or sets a value indicating whether to remove duplicates.
    /// </summary>
    public bool RemoveDuplicates { get; set; } = true;

    /// <summary>
    /// Gets or sets the sort order for the merged items.
    /// </summary>
    public SortOrder SortOrder { get; set; } = SortOrder.LastWatched;

    /// <summary>
    /// Gets or sets the plugin version.
    /// </summary>
    public string Version { get; set; } = "1.0.0";
}

/// <summary>
/// Sort order options for merged items.
/// </summary>
public enum SortOrder
{
    /// <summary>
    /// Sort by last watched date (most recent first).
    /// </summary>
    LastWatched,

    /// <summary>
    /// Sort by date added (newest first).
    /// </summary>
    DateAdded,

    /// <summary>
    /// Sort by name (alphabetical).
    /// </summary>
    Name,

    /// <summary>
    /// Sort by series name, then episode number.
    /// </summary>
    SeriesEpisode
}
