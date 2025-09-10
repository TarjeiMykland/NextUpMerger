# Usage Guide

This guide explains how to use the Jellyfin NextUp Merger plugin effectively.

## What the Plugin Does

The NextUp Merger plugin combines two Jellyfin home screen sections:

1. **Next Up** - Shows the next episode in series you've completed
2. **Continue Watching** - Shows episodes you've partially watched

Into a single **Continue Watching** section that displays both types of content.

## After Installation

Once installed and Jellyfin is restarted:

1. The plugin automatically activates
2. Your home screen will now show a single "Continue Watching" section
3. This section contains both:
   - Episodes you've partially watched
   - Next episodes in series you've completed

## Configuration

The plugin works with default settings, but you can customize it:

### Plugin Settings

Navigate to **Dashboard** > **Plugins** > **NextUp Merger** to access settings:

- **Enable Plugin**: Turn the plugin on/off
- **Maximum Items**: Set how many items to show (default: 50)
- **Show Next Up First**: Whether to prioritize Next Up items
- **Remove Duplicates**: Remove items that appear in both sections
- **Sort Order**: Choose how items are sorted:
  - Last Watched (default)
  - Date Added
  - Name (alphabetical)
  - Series & Episode

## Understanding the Merged Section

### What You'll See

The merged "Continue Watching" section will show:

1. **Partially Watched Episodes**: Episodes you started but didn't finish
2. **Next Episodes**: The next episode in series where you completed the previous episode

### Sorting

By default, items are sorted by:
1. Last watched date (most recent first)
2. Series name (alphabetical)

### Duplicate Handling

If an item appears in both the original "Next Up" and "Continue Watching" sections, the plugin will:
- Keep only one copy
- Prefer the "Continue Watching" version (partially watched)

## Troubleshooting

### Plugin Not Working

1. **Check Installation**: Ensure the DLL is in the correct plugins directory
2. **Restart Jellyfin**: The plugin requires a restart to activate
3. **Check Logs**: Look for errors in Jellyfin's log files
4. **Verify Permissions**: Ensure Jellyfin can read the plugin files

### No Items Showing

1. **Check Library**: Ensure you have TV shows with viewing history
2. **Check User**: Make sure you're logged in as the correct user
3. **Check Settings**: Verify the plugin is enabled and configured correctly

### Performance Issues

1. **Reduce Max Items**: Lower the maximum items setting
2. **Check Library Size**: Very large libraries may take longer to process
3. **Monitor Logs**: Check for any error messages

## Advanced Usage

### API Endpoints

The plugin provides REST API endpoints:

- `GET /NextUpMerger/ContinueWatching?userId={userId}&limit={limit}`
  - Returns merged continue watching items as JSON

### Custom Integration

Developers can integrate with the plugin using:

```csharp
// Get the plugin instance
var plugin = NextUpMergerPlugin.Instance;

// Get merged section for a user
var section = await plugin.GetMergedContinueWatchingSectionAsync(user, 50);
```

## Uninstalling

To remove the plugin:

1. Go to **Dashboard** > **Plugins**
2. Find "NextUp Merger"
3. Click **Uninstall**
4. Restart Jellyfin

Or manually:
1. Delete the plugin DLL from the plugins directory
2. Restart Jellyfin

## Support

If you encounter issues:

1. Check the [Issues](https://github.com/yourusername/jellyfin-nextup-merger/issues) page
2. Create a new issue with:
   - Jellyfin version
   - Plugin version
   - Error messages from logs
   - Steps to reproduce the issue

## Contributing

To contribute to the plugin:

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

See the [Development Guide](README.md#development) for more details.
