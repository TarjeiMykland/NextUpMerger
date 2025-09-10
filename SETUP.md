# GitHub Setup Guide

This guide will help you set up the Jellyfin NextUp Merger plugin on GitHub for easy installation.

## Prerequisites

- GitHub account
- Git installed on your local machine
- .NET 6.0 SDK installed

## Step 1: Create GitHub Repository

1. Go to [GitHub](https://github.com) and sign in
2. Click the "+" icon in the top right corner
3. Select "New repository"
4. Name it: `jellyfin-nextup-merger`
5. Make it **Public** (required for Jellyfin plugin installation)
6. Add a description: "Jellyfin plugin that merges Next Up and Continue Watching sections"
7. Don't initialize with README (we already have one)
8. Click "Create repository"

## Step 2: Upload Code

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/jellyfin-nextup-merger.git
   cd jellyfin-nextup-merger
   ```

2. Copy all the plugin files to this directory

3. Update the manifest.json with your GitHub username:
   - Replace `yourusername` with your actual GitHub username
   - Update the `sourceUrl` to point to your repository

4. Commit and push:
   ```bash
   git add .
   git commit -m "Initial commit - NextUp Merger plugin"
   git push origin main
   ```

## Step 3: Create a Release

1. Go to your repository on GitHub
2. Click "Releases" in the right sidebar
3. Click "Create a new release"
4. Tag version: `v1.0.0`
5. Release title: `NextUp Merger v1.0.0`
6. Description: Copy from CHANGELOG.md
7. Click "Publish release"

## Step 4: Test Installation

1. In Jellyfin, go to **Dashboard** > **Plugins** > **Repositories**
2. Click **Add Repository**
3. Enter: `https://raw.githubusercontent.com/yourusername/jellyfin-nextup-merger/main/manifest.json`
4. Go to **Plugins** > **Catalog**
5. Find "NextUp Merger" and click **Install**
6. Restart Jellyfin

## Step 5: Create Plugin Thumbnail

1. Create a 300x300 PNG image representing the plugin
2. Save it as `resources/thumb.png`
3. Commit and push the image
4. Update the manifest.json `imageUrl` to point to the raw GitHub URL

## Step 6: Enable GitHub Actions (Optional)

The repository includes a GitHub Actions workflow that will:
- Build the plugin automatically on push
- Create releases when you tag versions
- Generate the plugin package

To enable:
1. Go to your repository **Settings** > **Actions** > **General**
2. Enable "Allow all actions and reusable workflows"
3. Save changes

## Step 7: Update Manifest for New Versions

When you release a new version:

1. Update the version in `manifest.json`
2. Add a new version entry to the `versions` array
3. Update the `sourceUrl` to point to the new release
4. Add a `checksum` if you want to verify file integrity

Example for version 1.0.1:
```json
{
  "version": "1.0.1",
  "changelog": "Bug fixes and improvements",
  "targetAbi": "10.8.0.0",
  "sourceUrl": "https://github.com/yourusername/jellyfin-nextup-merger/releases/download/1.0.1/JellyfinNextUpMerger.zip",
  "checksum": "your-file-checksum-here",
  "timestamp": "2024-01-02T00:00:00Z"
}
```

## Troubleshooting

### Plugin Not Appearing in Catalog
- Ensure the repository is **public**
- Check that the manifest.json URL is accessible
- Verify the manifest.json format is correct
- Make sure you have a release with the plugin zip file

### Installation Fails
- Check that the zip file contains only the DLL
- Verify the DLL is compatible with your Jellyfin version
- Check Jellyfin logs for error messages

### Build Errors
- Ensure .NET 6.0 SDK is installed
- Check that all dependencies are available
- Verify the project file is correct

## Sharing Your Plugin

Once set up, you can share your plugin by providing users with:
- The manifest URL: `https://raw.githubusercontent.com/yourusername/jellyfin-nextup-merger/main/manifest.json`
- Or the repository URL for manual installation

Users can then add this URL in Jellyfin's plugin repositories to install your plugin automatically!
