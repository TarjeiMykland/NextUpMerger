@echo off
echo Building Jellyfin NextUp Merger Plugin...

REM Clean previous builds
if exist dist rmdir /s /q dist
mkdir dist

REM Build the project
echo Building project...
dotnet build --configuration Release --output dist

if %ERRORLEVEL% EQU 0 (
    echo Build successful!
    
    REM Copy manifest file
    copy manifest.json dist\
    
    REM Create plugin package (Jellyfin expects a specific structure)
    echo Creating plugin package...
    mkdir dist\package
    copy dist\JellyfinNextUpMerger.dll dist\package\
    
    REM Create zip package with just the DLL
    cd dist\package
    powershell Compress-Archive -Path * -DestinationPath ..\JellyfinNextUpMerger.zip -Force
    cd ..\..
    
    REM Clean up temporary directory
    rmdir /s /q dist\package
    
    echo Plugin package created: dist\JellyfinNextUpMerger.zip
    echo.
    echo Installation instructions:
    echo 1. Extract the DLL file to your Jellyfin plugins directory
    echo 2. Restart Jellyfin
    echo 3. The plugin will provide an API endpoint for merged continue watching
) else (
    echo Build failed!
    exit /b 1
)

pause
