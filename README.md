# Jellyfin NextUp Merger Plugin

A Jellyfin plugin that merges the "Next Up" and "Continue Watching" sections into a single unified "Continue Watching" row.

## Features

- **Section Merging**: Combines Next Up and Continue Watching items into one section
- **Smart Processing**: Removes duplicates between the two sections
- **Intelligent Sorting**: Sorts items by last watched date (most recent first)
- **Easy Installation**: Simple plugin installation via Jellyfin's plugin catalog
- **Jellyfin Integration**: Works seamlessly with Jellyfin's existing UI

## Installation

### Method 1: GitHub Repository (Recommended)

1. In Jellyfin, go to **Dashboard** > **Plugins** > **Repositories**
2. Click **Add Repository**
3. Enter the manifest URL: `https://raw.githubusercontent.com/TarjeiMykland/NextUpMerger/master/manifest.json`
4. Go to **Plugins** > **Catalog**
5. Find "NextUp Merger" and click **Install**
6. Restart Jellyfin

### Method 2: Manual Installation

1. Download the latest release from the [Releases](https://github.com/TarjeiMykland/NextUpMerger/releases) page
2. Extract the `.dll` file to your Jellyfin plugins directory:
   - **Windows**: `%UserProfile%\AppData\Local\jellyfin\plugins`
   - **Linux**: `/var/lib/jellyfin/plugins`
   - **Docker**: `/config/plugins`
3. Restart Jellyfin

## How It Works

The plugin automatically:

1. **Detects Sections**: Identifies both "Next Up" and "Continue Watching" sections on your home screen
2. **Merges Content**: Combines items from both sections into a single list
3. **Removes Duplicates**: Eliminates any items that appear in both sections
4. **Sorts Intelligently**: Orders items by last watched date (most recent first)
5. **Displays Unified**: Shows the merged results as a single "Continue Watching" row

## Configuration

The plugin works automatically once installed. No additional configuration is required.

### Available Settings

- **Enable/Disable**: Turn the plugin on or off
- **Maximum Items**: Set how many items to show in the merged section
- **Sort Order**: Choose how items are sorted (by last watched, date added, name, etc.)
- **Duplicate Handling**: Control how duplicates are removed


## Development

### Building from Source

1. Clone the repository:
   ```bash
   git clone https://github.com/TarjeiMykland/NextUpMerger.git
   cd NextUpMerger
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

- `Plugin.cs` - Main plugin class
- `PluginConfiguration.cs` - Plugin configuration and settings
- `PluginServiceRegistration.cs` - Dependency injection setup
- `BasicPlugin.cs` - Simplified plugin implementation
- `manifest.json` - Plugin metadata

## Requirements

- **Jellyfin Version**: Requires Jellyfin 10.8.0 or later
- **.NET Runtime**: Requires .NET 6.0 runtime
- **Plugin System**: Works with Jellyfin's built-in plugin system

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

1. Check the [Issues](https://github.com/TarjeiMykland/NextUpMerger/issues) page
2. Create a new issue with detailed information about your problem
3. Include your Jellyfin version and any relevant error messages

## Acknowledgments

- Inspired by the [Custom Tabs plugin](https://github.com/IAmParadox27/jellyfin-plugin-custom-tabs) by IAmParadox27
- Built for the Jellyfin community