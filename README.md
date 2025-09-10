# Jellyfin NextUp Merger Plugin

A Jellyfin plugin that merges the "Next Up" and "Continue Watching" sections into a single unified "Continue Watching" row.

## Features

- Combines Next Up and Continue Watching items into one section
- Removes duplicates between the two sections
- Sorts items by last watched date (most recent first)
- Maintains Jellyfin's native UI and functionality

## Installation

### Method 1: GitHub Repository (Recommended)

1. In Jellyfin, go to **Dashboard** > **Plugins** > **Repositories**
2. Click **Add Repository**
3. Enter the repository URL: `https://github.com/yourusername/jellyfin-nextup-merger`
4. Go to **Plugins** > **Catalog**
5. Find "NextUp Merger" and click **Install**
6. Restart Jellyfin

### Method 2: Manual Installation

1. Download the latest release from the [Releases](https://github.com/yourusername/jellyfin-nextup-merger/releases) page
2. Extract the `.dll` file to your Jellyfin plugins directory:
   - **Windows**: `%UserProfile%\AppData\Local\jellyfin\plugins`
   - **Linux**: `/var/lib/jellyfin/plugins`
   - **Docker**: `/config/plugins`
   - **Docker Compose**: Mount the plugins directory to your container
3. Restart Jellyfin

### Method 3: Build from Source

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

## How It Works

The plugin:

1. **Retrieves Data**: Gets items from both the "Next Up" and "Continue Watching" sections
2. **Merges Items**: Combines both lists into a single collection
3. **Removes Duplicates**: Eliminates any items that appear in both sections
4. **Sorts Results**: Orders items by last watched date (most recent first)
5. **Displays Unified List**: Shows the merged results as a single "Continue Watching" row

## Configuration

The plugin works automatically once installed. No additional configuration is required.

## Requirements

- Jellyfin 10.8.0 or later
- .NET 6.0 runtime

## Development

### Building from Source

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/jellyfin-nextup-merger.git
   cd jellyfin-nextup-merger
   ```

2. Build the plugin:
   ```bash
   dotnet build --configuration Release
   ```

3. The compiled plugin will be in `bin/Release/net6.0/`

### Project Structure

- `Plugin.cs` - Main plugin class
- `NextUpMergerService.cs` - Core merging logic
- `NextUpMergerController.cs` - API endpoints
- `PluginServiceRegistration.cs` - Dependency injection setup
- `manifest.json` - Plugin metadata

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Support

If you encounter any issues or have questions:

1. Check the [Issues](https://github.com/yourusername/jellyfin-nextup-merger/issues) page
2. Create a new issue with detailed information about your problem
3. Include your Jellyfin version and any relevant error messages

## Changelog

### Version 1.0.0
- Initial release
- Merges Next Up and Continue Watching sections
- Removes duplicates and sorts by last watched date
