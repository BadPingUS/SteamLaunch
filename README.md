# SteamLaunch

[![Build](https://github.com/BadPingUS/SteamLaunch/actions/workflows/build.yml/badge.svg)](https://github.com/BadPingUS/SteamLaunch/actions/workflows/build.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

A configurable Windows launcher for installed Steam games. SteamLaunch finds a
game in the local Steam libraries, reads the most recently used Steam account,
and starts the configured executable with Steam environment variables.

Originally developed in [BadPing](https://github.com/BadPingUS/BadPing), now
maintained as a standalone tool by [BadPing](https://github.com/BadPingUS).

## Requirements

- Windows. Windows x64 is the build and publish target used by CI.
- Steam installed in its default Program Files location, with a populated
  `steamapps/libraryfolders.vdf` and `config/loginusers.vdf`.
- The configured game installed in a Steam library and an existing Steam login
  marked as the most recent account.
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) to build from
  source. A self-contained published build does not require a separate runtime.

SteamLaunch starts the game's executable directly. It does not start or sign in
to Steam, establish ownership, or provide Steam authentication. Games can still
require the Steam client, their usual launcher, and a valid license.

## Build and run

```powershell
git clone https://github.com/BadPingUS/SteamLaunch.git
cd SteamLaunch
dotnet restore SteamLaunch.slnx --locked-mode
dotnet build SteamLaunch.slnx -c Release --no-restore
dotnet run --project SteamLaunch.csproj -c Release --no-build -- .\config.json
```

The tracked `config.json` is the original PUBG example. Its game-specific
arguments are historical and may need updating for your installed version.
Use [examples/config.minimal.json](examples/config.minimal.json) as a starting
point without those arguments:

```powershell
Copy-Item .\examples\config.minimal.json .\config.local.json
dotnet run --project SteamLaunch.csproj -c Release --no-build -- .\config.local.json
```

The optional first argument is the configuration file path. Without it,
SteamLaunch reads `config.json` from the **current working directory**. Keep
`config.local.json` for local edits; Git ignores that filename.

## Configuration

```json
{
  "steam": {
    "appid": "578080",
    "appname": "PUBG"
  },
  "path": "TslGame\\Binaries\\Win64\\TslGame.exe",
  "parameters": []
}
```

`steam.appname` is the installed directory name under `steamapps/common`, and
`path` is relative to that directory. `steam.appid` is a string. Always include
`parameters`, using an empty array when no arguments are needed.

See [configuration](docs/configuration.md) for field definitions, environment
variables, troubleshooting, and current limitations.

## Publish a portable Windows build

Run from the repository root:

```powershell
.\scripts\Publish.ps1
```

Distribute the **entire** `artifacts/win-x64` directory, including `config.json`,
the DLLs, and license notices. The script includes the matching .NET runtime
license and third-party notices. From that directory:

```powershell
.\SteamLaunch.exe .\config.json
```

GitHub Actions builds Debug and Release, publishes the same self-contained
Windows x64 bundle, and uploads it as `SteamLaunch-win-x64`. It does not create
a GitHub Release or test a real game launch.

## Development

- [Contributing](CONTRIBUTING.md): build checks and source conventions.
- [Architecture](docs/architecture.md): launch flow and repository layout.
- [Publishing](docs/publishing.md): BadPingUS repository setup and release steps.
- [Changelog](CHANGELOG.md): changes since the extraction.
- [Security](SECURITY.md): handling sensitive Steam account data.

## License and credits

[MIT](LICENSE). You may use, modify, and redistribute SteamLaunch while keeping
the copyright and license notice with copies or substantial portions of it.

Credits to the SteamLaunch contributors and the original BadPing project.
Third-party dependencies are listed in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
Steam is a trademark of Valve Corporation; this project is independently
maintained and is not affiliated with Valve.
