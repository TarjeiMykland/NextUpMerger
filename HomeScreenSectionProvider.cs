using Jellyfin.Data.Entities;
using Jellyfin.Model;
using Jellyfin.Plugin;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JellyfinNextUpMerger;

/// <summary>
/// Provides custom home screen sections for the NextUp Merger plugin.
/// </summary>
public class HomeScreenSectionProvider : IPlugin
{
    private readonly ILogger<HomeScreenSectionProvider> _logger;
    private readonly HomeScreenService _homeScreenService;

    /// <summary>
    /// Gets the plugin instance.
    /// </summary>
    public static HomeScreenSectionProvider? Instance { get; private set; }

    /// <summary>
    /// Gets the plugin name.
    /// </summary>
    public string Name => "NextUp Merger - Home Screen Provider";

    /// <summary>
    /// Gets the plugin description.
    /// </summary>
    public string Description => "Provides merged Continue Watching sections for the home screen";

    /// <summary>
    /// Gets the plugin version.
    /// </summary>
    public string Version => "1.0.0";

    /// <summary>
    /// Gets the plugin ID.
    /// </summary>
    public Guid Id => Guid.Parse("b2c3d4e5-f6g7-8901-bcde-f23456789012");

    /// <summary>
    /// Initializes a new instance of the <see cref="HomeScreenSectionProvider"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="homeScreenService">The home screen service.</param>
    public HomeScreenSectionProvider(ILogger<HomeScreenSectionProvider> logger, HomeScreenService homeScreenService)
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
        _logger.LogInformation("NextUp Merger Home Screen Provider loaded successfully");
    }

    /// <summary>
    /// Called when the plugin is unloaded.
    /// </summary>
    public void OnUnload()
    {
        _logger.LogInformation("NextUp Merger Home Screen Provider unloaded");
    }

    /// <summary>
    /// Gets custom home screen sections for a user.
    /// </summary>
    /// <param name="user">The user.</param>
    /// <param name="sections">The existing sections.</param>
    /// <returns>Modified sections with merged Continue Watching.</returns>
    public async Task<IEnumerable<HomeSection>> GetCustomSectionsAsync(User user, IEnumerable<HomeSection> sections)
    {
        try
        {
            _logger.LogDebug("Processing home screen sections for user {UserId}", user.Id);

            var sectionsList = sections.ToList();
            var modifiedSections = new List<HomeSection>();

            // Find and remove existing Next Up and Continue Watching sections
            var nextUpSection = sectionsList.FirstOrDefault(s => s.Type == HomeSectionType.NextUp);
            var continueWatchingSection = sectionsList.FirstOrDefault(s => s.Type == HomeSectionType.ContinueWatching);

            if (nextUpSection != null)
            {
                sectionsList.Remove(nextUpSection);
                _logger.LogDebug("Removed Next Up section");
            }

            if (continueWatchingSection != null)
            {
                sectionsList.Remove(continueWatchingSection);
                _logger.LogDebug("Removed Continue Watching section");
            }

            // Add all other sections
            modifiedSections.AddRange(sectionsList);

            // Create merged Continue Watching section
            var mergedSection = await _homeScreenService.GetMergedContinueWatchingSectionAsync(user, 50);
            modifiedSections.Add(mergedSection);

            _logger.LogDebug("Created merged Continue Watching section with {Count} items", mergedSection.Items.Count);

            return modifiedSections;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing home screen sections for user {UserId}", user.Id);
            return sections; // Return original sections on error
        }
    }
}
