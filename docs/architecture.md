# Architecture

SteamLaunch is a .NET 10 Windows console application. Its configuration,
Steam discovery, and process launch code are contained in a single project.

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
| `config.json` | PUBG example configuration. |
| `examples/config.minimal.json` | Minimal configuration with no game arguments. |
| `SteamLaunch.csproj`, `SteamLaunch.slnx` | Application project and solution. |
| `NuGet.Config`, `packages.lock.json`, `global.json` | Package restore, dependency locking, and SDK selection. |
| `.github/workflows/build.yml` | Windows compilation and portable publishing. |
| `scripts/Publish.ps1` | Publishes the bundle and includes dependency/runtime notices. |
