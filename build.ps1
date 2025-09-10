# PowerShell build script for Jellyfin NextUp Merger Plugin

param(
    [string]$Configuration = "Release",
    [string]$OutputPath = ".\dist"
)

Write-Host "Building Jellyfin NextUp Merger Plugin..." -ForegroundColor Green

# Clean previous builds
if (Test-Path $OutputPath) {
    Write-Host "Cleaning previous build..." -ForegroundColor Yellow
    Remove-Item -Recurse -Force $OutputPath
}

# Create output directory
New-Item -ItemType Directory -Path $OutputPath -Force | Out-Null

# Build the project
Write-Host "Building project..." -ForegroundColor Yellow
dotnet build --configuration $Configuration --output $OutputPath

if ($LASTEXITCODE -eq 0) {
    Write-Host "Build successful!" -ForegroundColor Green
    
    # Copy manifest file
    Copy-Item "manifest.json" $OutputPath
    
    # Create plugin package (Jellyfin expects a specific structure)
    $pluginName = "JellyfinNextUpMerger"
    $version = "1.0.0"
    $packageName = "$pluginName.zip"
    
    Write-Host "Creating plugin package: $packageName" -ForegroundColor Yellow
    
    # Create temporary directory for packaging
    $packageDir = "$OutputPath\package"
    New-Item -ItemType Directory -Path $packageDir -Force | Out-Null
    
    # Copy only the DLL file to the package directory
    Copy-Item "$OutputPath\JellyfinNextUpMerger.dll" $packageDir
    
    # Create zip package with just the DLL
    Compress-Archive -Path "$packageDir\*" -DestinationPath "$OutputPath\$packageName" -Force
    
    # Clean up temporary directory
    Remove-Item -Recurse -Force $packageDir
    
    Write-Host "Plugin package created: $OutputPath\$packageName" -ForegroundColor Green
    Write-Host "Installation instructions:" -ForegroundColor Cyan
    Write-Host "1. Extract the DLL file to your Jellyfin plugins directory" -ForegroundColor White
    Write-Host "2. Restart Jellyfin" -ForegroundColor White
    Write-Host "3. The plugin will automatically merge Next Up and Continue Watching sections" -ForegroundColor White
} else {
    Write-Host "Build failed!" -ForegroundColor Red
    exit 1
}
