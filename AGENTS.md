# Agent Instructions

SteamLaunch is a Windows console application built with the .NET 10 SDK.
Restore dependencies using the repository's `NuGet.Config`.

Match nearby code and formatting: block-scoped namespaces, `using` directives
inside namespaces, four-space indentation, and the existing naming style.
Keep public API XML documentation short, following the existing blocks.
Keep implementation notes between two empty `//` lines.

Build Debug and Release with `dotnet build SteamLaunch.slnx`. Verify packaging
with `./scripts/Publish.ps1`, which includes dependency and runtime notices.
There is no unit-test project; do not describe `dotnet test` as runtime coverage.
Do not launch an installed game during automated validation.

Keep launch behavior stable unless a behavior change is requested.
Update examples and documentation when configuration or launch behavior changes.
Keep credentials, Steam account data, IDE user settings, and binaries out of Git.
