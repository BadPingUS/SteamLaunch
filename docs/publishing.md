# Releases

## Build the portable bundle

Use Windows and the .NET 10 SDK. Run from the repository root:

```powershell
dotnet restore SteamLaunch.slnx --locked-mode
dotnet build SteamLaunch.slnx -c Debug --no-restore -warnaserror
dotnet build SteamLaunch.slnx -c Release --no-restore -warnaserror
.\scripts\Publish.ps1
```

The complete bundle is written to `artifacts/win-x64`. It includes the
executable, configuration, dependencies, .NET runtime, and license notices.

The [Build workflow](https://github.com/BadPingUS/SteamLaunch/actions/workflows/build.yml)
also uploads this bundle as `SteamLaunch-win-x64`. It does not automatically
create a GitHub Release.

## Prepare a release

1. Set the intended version in `SteamLaunch.csproj` and update `CHANGELOG.md`.
2. Build both configurations and publish the portable bundle.
3. Manually verify a game launch on Windows with a game and account you own.
   Record the tested Windows, Steam, and game versions.
4. Review the bundled `config.json` and license notices. Keep all runtime files
   and notices in the distribution.
5. Archive the full `artifacts/win-x64` directory, tag the reviewed commit, and
   create a GitHub Release with the archive and release notes.

Release notes should describe changes, tested configurations, and known
limitations. See [CONTRIBUTING.md](../CONTRIBUTING.md) for validation guidance.
