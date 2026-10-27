# Configuration

Pass one JSON file as the first argument:

```powershell
.\SteamLaunch.exe "C:\Configs\my-game.json"
```

Relative configuration paths are resolved against the launcher's current
working directory. With no argument, the default is `./config.json` in that
same directory. Further command-line arguments are not forwarded to the game;
use the JSON `parameters` array instead.

## Fields

| Field | Type | Meaning |
| --- | --- | --- |
| `steam.appid` | String | Steam application ID passed to the game environment. |
| `steam.appname` | String | Exact installed directory name under `steamapps/common`. |
| `path` | String | Executable path relative to the game's installed directory. |
| `parameters` | Array of strings | Arguments joined with spaces and passed to the executable. Use `[]` for none. |

Use complete configurations as shown in [the minimal example](../examples/config.minimal.json).
The current implementation does not validate every field; missing or null
objects, paths, or arguments can cause exceptions.

The existing `config.json` includes historical PUBG-specific arguments. It is
an example, and its flags are not a compatibility guarantee for current PUBG.
The minimal example uses the same executable path with an empty argument list.

## Discovery and account selection

1. Find Steam under `%ProgramFiles(x86)%\Steam` on a 64-bit OS, or
   `%ProgramFiles%\Steam` on a 32-bit OS.
2. Read `steamapps/libraryfolders.vdf` and enumerate numeric library entries
   with a `path` property, then each library's `steamapps/common` directories.
3. Match `steam.appname` to an installed directory and find `path` beneath it.
4. Read `config/loginusers.vdf` and select the first account with a nonzero
   `MostRecent` value. There is no account-selection argument.
5. Start the executable with shell execution disabled and wait up to one
   second for input-idle. The launcher does not wait for the game to exit.

## Environment

The game inherits the launcher's environment, with the following added values:

| Variable | Source or value |
| --- | --- |
| `STEAMID` | Selected account's Steam ID from the VDF property name. |
| `SteamPath` | Detected Steam installation directory. |
| `SteamUser`, `SteamAppUser` | Selected account's `AccountName`. |
| `SteamGameId`, `SteamAppId`, `SteamControllerAppId` | Configured `steam.appid`. |
| `ENABLE_VK_LAYER_VALVE_steam_overlay_1` | `1` |
| `SDL_GAMECONTROLLER_ALLOW_STEAM_VIRTUAL_GAMEPAD` | `1` |
| `EnableConfiguratorSupport` | `0` |
| `SteamStreamingHardwareEncodingNVIDIA` | `1` |
| `SteamStreamingHardwareEncodingAMD` | `1` |
| `SteamStreamingHardwareEncodingIntel` | `1` |

These variables do not authenticate an account or supply a Steam session.

## Current limitations

- Steam itself must be in the default Program Files location. Separate game
  libraries are discovered from its VDF file; a custom Steam installation path
  is not supported.
- Library entries need the modern object layout with a `path` property. Missing
  or inaccessible libraries and malformed VDF input can raise exceptions.
- Game-directory matching is case-sensitive. Use the actual folder name,
  which may differ from the name displayed in the Steam store.
- Arguments are joined into one string. Quote argument values yourself when
  they contain spaces; array entries are not escaped automatically.
- The game inherits the current working directory. SteamLaunch does not switch
  to the game's directory or import launch options from the Steam client.
- Existing environment variables with the same names can cause duplicate-key
  errors because the current implementation uses `Add`.
- `WaitForInputIdle` assumes a suitable Windows GUI process. Console programs
  or processes that exit immediately can raise an exception after starting.
- Handled failures print a message, pause for one second, and return normally.
  There is no consistent nonzero error-exit contract or `--help` option.

## Troubleshooting

| Message or symptom | Check |
| --- | --- |
| Config file does not exist | Pass its full path or run from the directory containing `config.json`. |
| Config file is unavailable | Check file permissions and whether another process has locked it. |
| Config file is malformatted | Validate JSON syntax and use the complete example structure. |
| Game is not installed | Match the exact folder name and check the Steam library paths. |
| `loginusers.vdf` is missing or has no recent account | Sign in through Steam normally and let it populate its local files. |
| Game executable does not exist | Check `path` against the current game's installed layout. |
| Game failed to launch | Check executable permissions, game prerequisites, and configured arguments. |
| Game exits after starting | Check Steam/client authentication and game-specific launcher requirements. |
