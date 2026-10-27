<#
.SYNOPSIS
Publishes the portable Windows x64 bundle with its license notices.
#>
[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string] $Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$RepositoryPath = Split-Path -Parent $PSScriptRoot
$PublishPath = Join-Path $RepositoryPath 'artifacts\win-x64'

Push-Location $RepositoryPath
try
{
    & dotnet publish SteamLaunch.csproj -c $Configuration -r win-x64 --self-contained true -p:RestoreLockedMode=true -o $PublishPath
    if ($LASTEXITCODE -ne 0)
    {
        throw "Publishing failed with exit code $LASTEXITCODE."
    }

    Copy-Item -LiteralPath 'LICENSE', 'THIRD_PARTY_NOTICES.md' -Destination $PublishPath

    $DependenciesPath = Join-Path $PublishPath 'SteamLaunch.deps.json'
    $Dependencies = Get-Content -LiteralPath $DependenciesPath -Raw | ConvertFrom-Json
    $RuntimeEntries = @($Dependencies.libraries.PSObject.Properties.Name | Where-Object { $_ -like 'runtimepack.Microsoft.NETCore.App.Runtime.win-x64/*' })
    if ($RuntimeEntries.Count -ne 1)
    {
        throw 'The published bundle does not identify exactly one Windows x64 runtime pack.'
    }

    $RuntimePackagePath = $RuntimeEntries[0].Substring('runtimepack.'.Length).ToLowerInvariant()
    $AssetsPath = Join-Path $RepositoryPath 'obj\project.assets.json'
    $Assets = Get-Content -LiteralPath $AssetsPath -Raw | ConvertFrom-Json
    $RuntimeNoticesFound = $false

    foreach ($PackageFolder in $Assets.packageFolders.PSObject.Properties.Name)
    {
        $RuntimePath = Join-Path $PackageFolder $RuntimePackagePath
        $RuntimeLicense = Join-Path $RuntimePath 'LICENSE.TXT'
        $RuntimeNotices = Join-Path $RuntimePath 'THIRD-PARTY-NOTICES.TXT'
        if ((Test-Path -LiteralPath $RuntimeLicense) -and (Test-Path -LiteralPath $RuntimeNotices))
        {
            Copy-Item -LiteralPath $RuntimeLicense -Destination (Join-Path $PublishPath 'DOTNET-LICENSE.TXT')
            Copy-Item -LiteralPath $RuntimeNotices -Destination (Join-Path $PublishPath 'DOTNET-THIRD-PARTY-NOTICES.TXT')
            $RuntimeNoticesFound = $true
            break
        }
    }

    if (!$RuntimeNoticesFound)
    {
        throw 'The resolved runtime pack license notices could not be found.'
    }

    Write-Host "Portable bundle: $PublishPath"
}
finally
{
    Pop-Location
}
