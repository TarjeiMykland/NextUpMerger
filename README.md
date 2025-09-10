# Jellyfin NextUp Merger Plugin

A Jellyfin plugin that provides an API endpoint to merge the "Next Up" and "Continue Watching" sections into a single unified "Continue Watching" row.

## Features

- **API Endpoint**: Provides a REST API to get merged continue watching items
- **Smart Merging**: Combines Next Up and Continue Watching items intelligently
- **Duplicate Removal**: Removes duplicates between the two sections
- **Configurable Sorting**: Sorts items by last watched date (most recent first)
- **Easy Integration**: Simple API that can be used by frontend modifications

## Installation

### Method 1: GitHub Repository (Recommended)

1. In Jellyfin, go to **Dashboard** > **Plugins** > **Repositories**
2. Click **Add Repository**
3. Enter the manifest URL: `https://raw.githubusercontent.com/yourusername/jellyfin-nextup-merger/main/manifest.json`
4. Go to **Plugins** > **Catalog**
5. Find "NextUp Merger" and click **Install**
6. Restart Jellyfin

### Method 2: Manual Installation

1. Download the latest release from the [Releases](https://github.com/yourusername/jellyfin-nextup-merger/releases) page
2. Extract the `.dll` file to your Jellyfin plugins directory:
   - **Windows**: `%UserProfile%\AppData\Local\jellyfin\plugins`
   - **Linux**: `/var/lib/jellyfin/plugins`
   - **Docker**: `/config/plugins`
3. Restart Jellyfin

## API Usage

The plugin provides a REST API endpoint to get merged continue watching items:

### Endpoint

```
GET /NextUpMerger/ContinueWatching?userId={userId}&limit={limit}
```

### Parameters

- `userId` (required): The Jellyfin user ID
- `limit` (optional): Maximum number of items to return (default: 50)

### Example

```bash
curl "http://your-jellyfin-server/NextUpMerger/ContinueWatching?userId=12345678-1234-1234-1234-123456789012&limit=20"
```

### Response

Returns a JSON array of media items that combines both Next Up and Continue Watching sections.

## Frontend Integration

To actually merge the sections in the Jellyfin web interface, you would need to:

1. **Install this plugin** (provides the API)
2. **Use a frontend modification** like:
   - Custom CSS/JavaScript injection
   - Browser extension
   - Custom Jellyfin theme
   - Another plugin that modifies the UI

### Example Frontend Code

```javascript
// Fetch merged continue watching items
async function getMergedContinueWatching(userId, limit = 50) {
    try {
        const response = await fetch(`/NextUpMerger/ContinueWatching?userId=${userId}&limit=${limit}`);
        const items = await response.json();
        return items;
    } catch (error) {
        console.error('Error fetching merged continue watching:', error);
        return [];
    }
}

// Use the merged items to replace the original sections
async function replaceHomeSections() {
    const userId = getCurrentUserId(); // Get current user ID
    const mergedItems = await getMergedContinueWatching(userId);
    
    // Hide original Next Up and Continue Watching sections
    document.querySelectorAll('.section[data-section="nextup"], .section[data-section="continuewatching"]').forEach(section => {
        section.style.display = 'none';
    });
    
    // Create new merged section
    createMergedSection(mergedItems);
}
```

## Configuration

The plugin works with default settings. No additional configuration is required.

## How It Works

1. **API Endpoint**: The plugin provides a REST API endpoint
2. **Data Merging**: Combines items from both Next Up and Continue Watching sections
3. **Smart Processing**: Removes duplicates and sorts by last watched date
4. **Frontend Integration**: The API can be consumed by frontend modifications

## Development

### Building from Source

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/jellyfin-nextup-merger.git
   cd jellyfin-nextup-merger
   ```

2. Build the plugin:
   ```bash
   # Windows
   .\build.ps1
   
   # Linux/macOS
   ./build.sh
   ```

3. Copy the generated DLL from the `dist` folder to your Jellyfin plugins directory
4. Restart Jellyfin

### Project Structure

- `NextUpMergerPlugin.cs` - Main plugin class
- `NextUpMergerService.cs` - Core merging logic
- `NextUpMergerApiController.cs` - REST API endpoints
- `manifest.json` - Plugin metadata

## Limitations

- **API Only**: This plugin provides an API endpoint but doesn't directly modify the Jellyfin UI
- **Frontend Required**: You need additional frontend code to actually merge the sections in the interface
- **Jellyfin Version**: Requires Jellyfin 10.10.0 or later

## Future Enhancements

- Direct UI modification (requires deeper Jellyfin integration)
- Configuration options for sorting and filtering
- Custom section names and styling
- Integration with Jellyfin's plugin system for UI modifications

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Support

If you encounter any issues:

1. Check the [Issues](https://github.com/yourusername/jellyfin-nextup-merger/issues) page
2. Create a new issue with detailed information about your problem
3. Include your Jellyfin version and any relevant error messages

## Acknowledgments

- Inspired by the [Custom Tabs plugin](https://github.com/IAmParadox27/jellyfin-plugin-custom-tabs) by IAmParadox27
- Built for the Jellyfin community