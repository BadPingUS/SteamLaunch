# Contributing

Use Windows and the .NET 10 SDK. Restore uses nuget.org only; no private feed,
BadPing checkout, or GitHub token is needed.

```powershell
dotnet restore SteamLaunch.slnx --locked-mode
dotnet build SteamLaunch.slnx -c Debug --no-restore -warnaserror
dotnet build SteamLaunch.slnx -c Release --no-restore -warnaserror
.\scripts\Publish.ps1
```

For dependency changes, run `dotnet restore SteamLaunch.slnx --force-evaluate`
and include the updated `packages.lock.json` in the pull request.

## Source conventions

- Follow nearby code: block-scoped namespaces, `using` directives inside the
  namespace, four-space indentation, and braces on their own line.
- Preserve the existing member, local, and parameter naming conventions.
- Add short XML documentation blocks to public APIs. Prefer a single sentence
  between the existing `/// <summary>` and `/// </summary>` lines.
- Keep implementation notes between two empty `//` lines, as in `Program.cs`.
- Keep changes focused and update configuration examples when behavior changes.

## Validation

There is no automated unit-test project yet. `dotnet test SteamLaunch.slnx`
does not exercise the launcher. CI checks compilation and portable publishing.

For changes to configuration handling, use a missing file and malformed JSON
to check the diagnostic messages before trying a real game. These error paths
currently return normally, so the process exit code does not distinguish failure.

For a manual launch check, use a game you own with Steam already signed in.
Verify library discovery, account selection, arguments, and the resulting game
process. Include the Windows, Steam, and game versions in the pull request.
Do not upload Steam account files or identify other users in logs.

## Pull requests

Explain the problem, resulting behavior, and checks performed. Include steps
to reproduce issues with custom Steam locations or library layouts. Report
sensitive issues through the process in [SECURITY.md](SECURITY.md).
