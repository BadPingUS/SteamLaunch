# Changelog

## Unreleased

- Extracted SteamLaunch from `BadPing/tools/SteamLaunch`, preserving its source
  history from 2021 onward.
- Added a standalone solution, .NET 10 SDK selection, public NuGet source,
  dependency lock file, and Windows target metadata.
- Removed the unused ACore package reference and excluded Visual Studio user
  settings from the new repository.
- Added MIT licensing, configuration examples, contribution guidance, and
  Windows build/publish automation.

The extraction preserves the existing launcher behavior and original PUBG
configuration. No game compatibility or runtime fixes are included.
