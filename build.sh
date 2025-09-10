#!/bin/bash

# Bash build script for Jellyfin NextUp Merger Plugin

CONFIGURATION=${1:-Release}
OUTPUT_PATH=${2:-./dist}

echo "Building Jellyfin NextUp Merger Plugin..."

# Clean previous builds
if [ -d "$OUTPUT_PATH" ]; then
    echo "Cleaning previous build..."
    rm -rf "$OUTPUT_PATH"
fi

# Create output directory
mkdir -p "$OUTPUT_PATH"

# Build the project
echo "Building project..."
dotnet build --configuration "$CONFIGURATION" --output "$OUTPUT_PATH"

if [ $? -eq 0 ]; then
    echo "Build successful!"
    
    # Copy manifest file
    cp manifest.json "$OUTPUT_PATH"
    
    # Create plugin package
    PLUGIN_NAME="JellyfinNextUpMerger"
    VERSION="1.0.0"
    PACKAGE_NAME="$PLUGIN_NAME-$VERSION.zip"
    
    echo "Creating plugin package: $PACKAGE_NAME"
    
    # Create zip package
    cd "$OUTPUT_PATH"
    zip -r "$PACKAGE_NAME" *
    cd ..
    
    echo "Plugin package created: $OUTPUT_PATH/$PACKAGE_NAME"
    echo "Installation instructions:"
    echo "1. Extract the DLL file to your Jellyfin plugins directory"
    echo "2. Restart Jellyfin"
    echo "3. The plugin will automatically merge Next Up and Continue Watching sections"
else
    echo "Build failed!"
    exit 1
fi
