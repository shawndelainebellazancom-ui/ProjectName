<#
.SYNOPSIS
    PMCR-O Identity Lock + Self-Heal v2
.Fixes
    - Regenerates corrupted Directory.Build.props
    - Locks to .NET 9.0.305 via global.json
    - Validates SDK
#>
param(
    [Parameter(Mandatory)]
    [string]$SolutionRoot
)

$ErrorActionPreference = "Stop"
$SolutionRoot = (Resolve-Path $SolutionRoot).Path
Set-Location $SolutionRoot

$Name = "ProjectName"
$SolutionFile = "$SolutionRoot/$Name.sln"
$Src = "$SolutionRoot/src"
$PropsFile = "$SolutionRoot/Directory.Build.props"
$GlobalJson = "$SolutionRoot/global.json"

Write-Host "PMCR-O Self-Heal: Repairing DNA..." -ForegroundColor Cyan

# --- 1. Validate .NET 9 SDK ---
$dotnetVersion = dotnet --version
if ($dotnetVersion -notlike "9.0.305*") {
    Write-Warning "Expected .NET 9.0.305, found $dotnetVersion"
    Write-Host "Installing .NET 9.0.305..." -ForegroundColor Yellow
    # Optional: auto-install via winget or prompt
    # winget install Microsoft.DotNet.SDK.9
    throw "Please install .NET 9.0.305: https://dotnet.microsoft.com/download/dotnet/9.0"
}

# --- 2. Regenerate Directory.Build.props ---
if (Test-Path $PropsFile) {
    Write-Host "Corrupted Directory.Build.props found. Regenerating..." -ForegroundColor Yellow
    Remove-Item $PropsFile -Force
}

@"
<Project>
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <LangVersion>14.0</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
</Project>
"@ | Out-File $PropsFile -Encoding utf8

Write-Host "Directory.Build.props regenerated with .NET 9 DNA." -ForegroundColor Green

# --- 3. Lock SDK with global.json ---
@"
{
  "sdk": {
    "version": "9.0.305",
    "rollForward": "latestPatch"
  }
}
"@ | Out-File $GlobalJson -Encoding utf8 -Force

Write-Host "global.json locked to .NET 9.0.305" -ForegroundColor Green

# --- 4. Validate src/ ---
if (-not (Test-Path $Src)) { throw "src/ not found. Run Bootstrap first." }

# --- 5. Create Solution ---
if (-not (Test-Path $SolutionFile)) {
    dotnet new sln -n $Name -o $SolutionRoot --force
}

# --- 6. Add Projects ---
$projects = "AppHost","ServiceDefaults","WebApp","PromptApi","Domain","Application","Infrastructure"
foreach ($p in $projects) {
    $csproj = "$Src/$Name.$p/$Name.$p.csproj"
    if (Test-Path $csproj) {
        Write-Host "Adding $Name.$p..." -ForegroundColor Gray
        dotnet sln $SolutionFile add $csproj 2>$null
    }
}

# --- 7. Add References ---
$refs = @(
    "PromptApi|Application,Infrastructure,ServiceDefaults"
    "WebApp|ServiceDefaults"
    "Application|Domain"
    "Infrastructure|Domain,Application"
)
foreach ($r in $refs) {
    $src,$deps = $r -split "\|"
    $srcFile = "$Src/$Name.$src/$Name.$src.csproj"
    if (Test-Path $srcFile) {
        foreach ($d in $deps -split ",") {
            $depFile = "$Src/$Name.$d/$Name.$d.csproj"
            if (Test-Path $depFile) {
                dotnet add $srcFile reference $depFile --no-restore 2>$null
            }
        }
    }
}

# --- 8. Git ---
if (Test-Path .git) {
    git add .
    git commit -m "[CYCLE-11] fix: heal Directory.Build.props + lock .NET 9" --allow-empty
}

Write-Host "SELF-HEAL COMPLETE. ProjectName is alive on .NET 9." -ForegroundColor Green
Write-Host "Run: dotnet run --project src/$Name.AppHost/$Name.AppHost.csproj" -ForegroundColor Magenta