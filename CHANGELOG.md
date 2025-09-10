# Changelog

All notable changes to the Jellyfin NextUp Merger plugin will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2024-01-01

### Added
- Initial release of NextUp Merger plugin
- Merges Next Up and Continue Watching sections into a single row
- Duplicate removal between sections
- Sorting by last watched date (most recent first)
- REST API endpoint for merged continue watching items
- Plugin manifest and build configuration
- Comprehensive documentation and README

### Features
- Automatic merging of Next Up and Continue Watching items
- Intelligent duplicate detection based on series and episode information
- Chronological sorting with most recently watched items first
- Seamless integration with Jellyfin's existing UI
- No configuration required - works out of the box

### Technical Details
- Built for Jellyfin 10.8.0+
- .NET 6.0 target framework
- Plugin-based architecture following Jellyfin standards
- Comprehensive logging and error handling
- RESTful API design for future extensibility
