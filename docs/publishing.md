# Publishing to BadPingUS

## Repository information

| Setting | Value |
| --- | --- |
| Owner | `BadPingUS` |
| Name | `SteamLaunch` |
| Description | `Configurable Windows launcher for Steam games with automatic library discovery, custom launch arguments, and Steam environment setup.` |
| Default branch | `main` |
| License | MIT |
| Topics | `steam`, `windows`, `launcher`, `dotnet`, `csharp`, `gaming` |

Select visibility when creating the GitHub repository. Public visibility makes
the source and imported author/commit metadata visible to everyone.

## First push

The extracted local repository already has its source history, standalone
setup commit, `main` branch, and `origin` configured as:

```text
https://github.com/BadPingUS/SteamLaunch.git
```

From the local repository, use an authenticated GitHub CLI account with
permission to create repositories in BadPingUS:

```powershell
gh repo create BadPingUS/SteamLaunch --public --description "Configurable Windows launcher for Steam games with automatic library discovery, custom launch arguments, and Steam environment setup."
git push -u origin main
gh repo edit BadPingUS/SteamLaunch --add-topic steam --add-topic windows --add-topic launcher --add-topic dotnet --add-topic csharp --add-topic gaming
```

Use `--private` instead of `--public` if desired. If creating it through the
GitHub website, create an **empty** repository, then run the push command.
Do not initialize another README, license, or `.gitignore` on GitHub.

This extraction does not create a remote repository or push any commits.

## Repository settings

- Enable Actions and check the Build workflow after the first push.
- Protect `main` with pull-request review and the workflow's `build (Debug)`,
  `build (Release)`, and `publish` checks when appropriate for the repository.
- Enable private vulnerability reporting if maintainers can receive reports.
- Keep the MIT license and third-party notices in redistributed builds.

## Release preparation

1. Update the project version and `CHANGELOG.md` for the intended release.
2. Build both configurations and publish the portable Windows x64 bundle using
   the commands in [CONTRIBUTING.md](../CONTRIBUTING.md).
3. Manually verify a game launch on a supported Windows machine with an account
   and game you own. Record the tested versions and configuration.
4. Check the license notices included by `scripts/Publish.ps1`, review
   `config.json`, and archive the full published directory.
5. Tag the reviewed commit and create a GitHub Release with that archive and
   release notes. The existing workflow only uploads Actions artifacts.

The inherited project version is not evidence of a published release. No
release tag or compatibility claim is created by this repository setup.
