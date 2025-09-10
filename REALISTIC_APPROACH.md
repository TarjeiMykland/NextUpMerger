# Realistic Approach to NextUp Merger Plugin

Based on research of existing Jellyfin plugins like the [Custom Tabs plugin](https://github.com/IAmParadox27/jellyfin-plugin-custom-tabs), I've created a more realistic implementation that works within Jellyfin's plugin architecture.

## Why This Approach?

After studying working Jellyfin plugins, I realized that:

1. **Direct UI Modification is Complex**: Plugins that directly modify Jellyfin's home screen require deep integration with Jellyfin's internal APIs
2. **API-First Approach is More Practical**: Providing an API endpoint is more reliable and maintainable
3. **Frontend Integration is Flexible**: Users can choose how to integrate the merged data

## What This Plugin Provides

### ✅ **API Endpoint**
- REST API to get merged continue watching items
- Combines Next Up and Continue Watching data
- Removes duplicates and sorts intelligently
- Easy to integrate with frontend modifications

### ✅ **Core Functionality**
- Smart merging logic
- Duplicate detection
- Configurable sorting
- Error handling and logging

### ❌ **What It Doesn't Do (Yet)**
- Direct UI modification (requires deeper Jellyfin integration)
- Automatic section replacement
- Built-in frontend changes

## How to Use

### Step 1: Install the Plugin
1. Add the manifest URL to Jellyfin: `https://raw.githubusercontent.com/yourusername/jellyfin-nextup-merger/main/manifest.json`
2. Install from the plugin catalog
3. Restart Jellyfin

### Step 2: Use the API
The plugin provides an endpoint:
```
GET /NextUpMerger/ContinueWatching?userId={userId}&limit={limit}
```

### Step 3: Frontend Integration
Use the provided `frontend-example.js` or create your own frontend code to:
1. Call the API to get merged data
2. Hide original Next Up and Continue Watching sections
3. Create a new merged section with the combined data

## Example Usage

```javascript
// Get merged continue watching items
const response = await fetch('/NextUpMerger/ContinueWatching?userId=123&limit=50');
const mergedItems = await response.json();

// Use the merged items to create a unified section
createMergedSection(mergedItems);
```

## Benefits of This Approach

1. **Reliable**: Works within Jellyfin's plugin system
2. **Flexible**: Users can customize how they display the merged data
3. **Maintainable**: Easier to update and debug
4. **Extensible**: Can be enhanced with more features

## Future Enhancements

To make this plugin even better, we could:

1. **Add Configuration UI**: Let users configure sorting and filtering options
2. **Create a Frontend Plugin**: A companion plugin that handles the UI modification
3. **Add More Endpoints**: Provide APIs for other section combinations
4. **Improve Integration**: Work with Jellyfin's plugin system for deeper integration

## Comparison with Custom Tabs Plugin

The [Custom Tabs plugin](https://github.com/IAmParadox27/jellyfin-plugin-custom-tabs) works differently because:
- It modifies the title bar (different from home screen sections)
- It uses Jellyfin's plugin system for UI modifications
- It has specific APIs for tab management

Our plugin focuses on data merging and provides an API that can be consumed by frontend modifications.

## Getting Started

1. **Build the Plugin**: Use the provided build scripts
2. **Test the API**: Verify the endpoint works with your Jellyfin instance
3. **Create Frontend Code**: Use the example JavaScript or create your own
4. **Deploy**: Install the plugin and integrate the frontend code

This approach gives you a working foundation that can be enhanced over time!
