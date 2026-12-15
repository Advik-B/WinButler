<#
.SYNOPSIS
  Regenerates the vendored Purrimer Avalonia layer (Purrimer/) from purrimer-build.

.DESCRIPTION
  Runs `purrimer build` for the Avalonia target, using WinButler's namespace and assembly
  name so the generated avares:// URIs resolve inside this project, then replaces the
  Purrimer/ folder with the result. Purrimer/README.md is ours and is kept.

  Needs uv (https://docs.astral.sh/uv/) and a clone of
  https://github.com/Advik-B/purrimer-build.

.PARAMETER BuildRepo
  Path to the purrimer-build clone. Defaults to a sibling folder of this repo.

.EXAMPLE
  pwsh tools/purrimer/regen.ps1
  pwsh tools/purrimer/regen.ps1 -BuildRepo D:\src\purrimer-build
#>
param(
    [string]$BuildRepo = (Join-Path $PSScriptRoot '..\..\..\purrimer-build')
)

$ErrorActionPreference = 'Stop'

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..')
$target = Join-Path $repoRoot 'Purrimer'
$BuildRepo = Resolve-Path $BuildRepo
$out = Join-Path ([IO.Path]::GetTempPath()) ("purrimer-" + [guid]::NewGuid().ToString('N'))

Push-Location $BuildRepo
try {
    $commit = (git rev-parse --short HEAD).Trim()
    uv run purrimer build --targets avalonia `
        --avalonia-namespace WinButler.Purrimer `
        --avalonia-assembly WinButler `
        --out $out --clean
    if ($LASTEXITCODE -ne 0) { throw "purrimer build failed ($LASTEXITCODE)" }
}
finally {
    Pop-Location
}

$generated = Join-Path $out 'avalonia\Purrimer'
if (-not (Test-Path (Join-Path $generated 'Purrimer.axaml'))) {
    throw "Generated output not found at $generated"
}

# Keep our hand-written README, replace everything else.
$readme = Join-Path $target 'README.md'
$readmeText = if (Test-Path $readme) { Get-Content $readme -Raw } else { $null }

if (Test-Path $target) { Remove-Item $target -Recurse -Force }
Copy-Item $generated $target -Recurse
if ($readmeText) { Set-Content -Path $readme -Value $readmeText -NoNewline }

Remove-Item $out -Recurse -Force
Write-Host "Purrimer regenerated from purrimer-build $commit into $target"
