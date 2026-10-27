# Architecture

SteamLaunch is a single .NET console executable. It does not reference the
BadPing solution, libraries, assets, or private package feeds.

## Launch flow

`Program.Main` reads the selected JSON configuration and checks that the game
directory is present. `LaunchGameAsync` reads Steam's most recent account,
resolves the executable, constructs its environment, and starts the process.

`SteamUtils` discovers the default Steam installation, reads the library VDF,
and enumerates games. `Config` and `ConfigSteamApp` define the JSON contract.
Gameloop.Vdf parses Valve KeyValues data; its JSON converter and Newtonsoft.Json
provide the object traversal and configuration deserialization.

## Repository layout

| Path | Purpose |
| --- | --- |
| `Program.cs` | Entry point and process launch. |
| `Helpers/SteamUtils.cs` | Steam/library discovery and path comparison. |
| `Models/` | Configuration models. |
| `config.json` | Original PUBG configuration. |
| `examples/config.minimal.json` | Minimal configuration with no game arguments. |
| `SteamLaunch.csproj`, `SteamLaunch.slnx` | Standalone project and solution. |
| `NuGet.Config`, `packages.lock.json`, `global.json` | Public restore and SDK selection. |
| `.github/workflows/build.yml` | Windows compilation and portable publishing. |
| `scripts/Publish.ps1` | Publishes the bundle and includes dependency/runtime notices. |

## Extraction provenance

The repository preserves the 12 commits that changed the six tracked source,
project, and configuration files under `BadPing/tools/SteamLaunch`. Their paths
were moved to this repository's root. Commit hashes changed during filtering;
original authors, dates, messages, and file revisions were retained.

BadPing's unrelated source, private NuGet configuration, build output, and
Visual Studio `.user` files are excluded from the entire imported history.
Historical project revisions retain their original dependency references;
the standalone setup removes the unused ACore dependency at the new tip.
