<div align="center">

# SteamLaunch

**A configurable Windows launcher for installed Steam games.**

Find your game, set its arguments, and launch with Steam environment variables.

[![CI: Windows](https://img.shields.io/badge/CI-Windows-2088FF?logo=githubactions&logoColor=white)](https://github.com/BadPingUS/SteamLaunch/actions/workflows/build.yml)
[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/10.0)
![Windows x64](https://img.shields.io/badge/Windows-x64-0078D4)
[![License: MIT](https://img.shields.io/badge/License-MIT-22C55E)](LICENSE)

[Quick start](#quick-start) &nbsp;·&nbsp;
[Configuration](#configuration) &nbsp;·&nbsp;
[Portable build](#portable-build) &nbsp;·&nbsp;
[Documentation](#documentation)

</div>

---

SteamLaunch discovers installed games across your Steam libraries, reads the
most recently used local Steam account, and starts the configured executable
with your launch arguments. One JSON file defines what to run.

| Feature | What it does |
| :--- | :--- |
| **Library discovery** | Finds game directories across the libraries registered with Steam. |
| **Custom configuration** | Sets the app ID, executable, and arguments from JSON. |
| **Portable builds** | Publishes for Windows x64 with the .NET runtime included. |

## Quick start

You need **Windows**, the **[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)**,
and **Steam installed in its default Program Files location**. The game must
already be installed, with an existing Steam login marked as the most recent
account. Windows x64 is the CI build and publish target.

### 1. Build

```powershell
git clone https://github.com/BadPingUS/SteamLaunch.git
cd SteamLaunch
dotnet restore SteamLaunch.slnx --locked-mode
dotnet build SteamLaunch.slnx -c Release --no-restore
```

### 2. Configure

Copy the minimal PUBG example, then edit it for your installed game:

```powershell
Copy-Item .\examples\config.minimal.json .\config.local.json
```

`config.local.json` is ignored by Git, so you can keep your own launch settings
without modifying the tracked example.

### 3. Launch

```powershell
dotnet run --project SteamLaunch.csproj -c Release --no-build -- .\config.local.json
```

> [!NOTE]
> SteamLaunch starts the game's executable directly. Steam or the game's usual
> launcher may still need to be running and signed in. SteamLaunch does not
> authenticate an account or replace the game's license requirements.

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

| Field | What to set |
| :--- | :--- |
| `steam.appid` | The Steam application ID, as a string. |
| `steam.appname` | The exact installed directory name under `steamapps/common`. |
| `path` | The executable path relative to that game directory. |
| `parameters` | An array of argument strings. Use `[]` when no arguments are needed. |

Pass the configuration file as the first argument. Without one, SteamLaunch
reads `config.json` from the **current working directory**. Game arguments belong
in `parameters`; additional arguments to SteamLaunch are not forwarded.

> [!IMPORTANT]
> The tracked `config.json` contains historical PUBG-specific flags. Review
> them before use, or start with [the minimal example](examples/config.minimal.json).
> Argument strings are joined with spaces; values containing spaces need their
> own quoting.

The [configuration guide](docs/configuration.md) covers environment variables,
Steam path requirements, troubleshooting, and current limitations.

## Portable build

Run from the repository root:

```powershell
.\scripts\Publish.ps1
```

The bundle is written to **`artifacts/win-x64`**, with the .NET runtime,
configuration, dependencies, and license notices included. No separate .NET
installation is required on the destination machine.

Distribute the **entire directory**. To launch from inside it:

```powershell
.\SteamLaunch.exe .\config.json
```

<details>
<summary><strong>GitHub Actions artifacts</strong></summary>

The [Build workflow](https://github.com/BadPingUS/SteamLaunch/actions/workflows/build.yml)
compiles Debug and Release, publishes the same portable Windows x64 bundle,
and uploads it as `SteamLaunch-win-x64`.

The workflow uploads an Actions artifact. It does not create a GitHub Release
or test a real game launch.

</details>

## Documentation

| Guide | Covers |
| :--- | :--- |
| [Configuration](docs/configuration.md) | JSON fields, Steam discovery, environment variables, and troubleshooting. |
| [Contributing](CONTRIBUTING.md) | Build checks, code style, and pull requests. |
| [Architecture](docs/architecture.md) | Launch flow, repository layout, and extraction history. |
| [Publishing](docs/publishing.md) | BadPingUS repository setup and release preparation. |
| [Changelog](CHANGELOG.md) | Changes since the extraction. |
| [Security](SECURITY.md) | Handling Steam account data and reporting sensitive issues. |

## License and credits

Released under the [MIT license](LICENSE). Use, modify, and redistribute it while
keeping the copyright and license notice with copies or substantial portions.

Originally developed in [BadPing](https://github.com/BadPingUS/BadPing).
Credits to the SteamLaunch contributors; dependency credits are in
[third-party notices](THIRD_PARTY_NOTICES.md).

<sub>Steam is a trademark of Valve Corporation. SteamLaunch is independently maintained and is not affiliated with Valve.</sub>
