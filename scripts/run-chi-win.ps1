param(
  [string]$RepoRoot = (Resolve-Path "$PSScriptRoot\..").Path
)

$envFile = Join-Path $RepoRoot ".env"
if (-not (Test-Path $envFile)) {
  throw ".env not found at $envFile"
}

Get-Content $envFile | ForEach-Object {
  $line = $_.Trim()
  if ([string]::IsNullOrWhiteSpace($line) -or $line.StartsWith("#")) {
    return
  }

  $parts = $line -split "=", 2
  if ($parts.Length -eq 2) {
    [Environment]::SetEnvironmentVariable($parts[0], $parts[1], "Process")
  }
}

# Force local Windows paths for native run.
[Environment]::SetEnvironmentVariable("ALLOWED_PROJECT_ROOTS", $RepoRoot, "Process")
[Environment]::SetEnvironmentVariable("DIRMAP_OUTPUT", (Join-Path $RepoRoot "docs\allowed-roots-map.md"), "Process")
[Environment]::SetEnvironmentVariable("APPROVAL_STORE_PATH", (Join-Path $RepoRoot "data\approvals.json"), "Process")
[Environment]::SetEnvironmentVariable("DOTNET_ENVIRONMENT", "Development", "Process")

$dotnet = Join-Path $env:USERPROFILE ".dotnet-local\dotnet.exe"
& $dotnet run --no-build --project (Join-Path $RepoRoot "src\Vlr.Assistant.Host\Vlr.Assistant.Host.csproj")
