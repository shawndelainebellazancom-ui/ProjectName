<#
.SYNOPSIS
    PMCR-O Reality Sync v4: Generate missing structure to match your current layout.
.DESCRIPTION
    - Preserves design-assets, docs, .template.config
    - Creates only missing ProjectName.* projects
    - Adds references
    - Injects Directory.Build.props if missing
    - Spawns ProjectName.Tooling (optional)
.PARAMETER SolutionRoot
    Path to your ProjectName folder
.PARAMETER SpawnTooling
    Switch to create ProjectName.Tooling
#>
param(
    [Parameter(Mandatory)]
    [string]$SolutionRoot,
    [switch]$SpawnTooling
)

$ErrorActionPreference = "Stop"
$SolutionRoot = (Resolve-Path $SolutionRoot).Path
Set-Location $SolutionRoot

$SolutionName = "ProjectName"
$SolutionFile = "$SolutionRoot/$SolutionName.sln"
$Src = "$SolutionRoot/src"
$Scripts = "$SolutionRoot/scripts"

Write-Host "PMCR-O Reality Sync: Aligning to your current layout..." -ForegroundColor Cyan

# --- 1. Validate Core ---
if (-not (Test-Path $Src)) { New-Item -ItemType Directory -Path $Src -Force | Out-Null }
if (-not (Test-Path $Scripts)) { New-Item -ItemType Directory -Path $Scripts -Force | Out-Null }

# --- 2. Directory.Build.props (if missing) ---
$propsPath = "$SolutionRoot/Directory.Build.props"
if (-not (Test-Path $propsPath)) {
    @"
<Project>
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <LangVersion>14.0</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
"@ | Out-File $propsPath -Encoding utf8
}

# --- 3. Create Solution (if missing) ---
if (-not (Test-Path $SolutionFile)) {
    dotnet new sln -n $SolutionName -o $SolutionRoot --force
}

# --- 4. Define Required Projects (from your layout) ---
$required = @(
    "AppHost|aspire-apphost"
    "ServiceDefaults|aspire-servicedefaults"
    "WebApp|blazor"
    "PromptApi|webapi"
    "Domain|classlib"
    "Application|classlib"
    "Infrastructure|classlib"
)

$existing = @{}
Get-ChildItem -Path $Src -Directory | ForEach-Object {
    $name = $_.Name
    if ($name -match "^$SolutionName\.(.+)$") {
        $suffix = $matches[1]
        $csproj = "$($_.FullName)/$name.csproj"
        if (Test-Path $csproj) { $existing[$suffix] = $csproj }
    }
}

foreach ($p in $required) {
    $suffix, $tmpl = $p -split "\|"
    $full = "$SolutionName.$suffix"
    $path = "$Src/$full"
    $csproj = "$path/$full.csproj"

    if (-not $existing[$suffix]) {
        Write-Host "Creating missing: $full" -ForegroundColor Yellow
        dotnet new $tmpl -o $path --name $full --no-restore --force
        if (Test-Path $csproj) {
            dotnet sln $SolutionFile add $csproj 2>$null
            $existing[$suffix] = $csproj
        }
    } else {
        Write-Host "Already exists: $full" -ForegroundColor Gray
    }
}

# --- 5. Add References ---
$refs = @(
    "PromptApi|Application,Infrastructure,ServiceDefaults"
    "WebApp|ServiceDefaults"
    "Application|Domain"
    "Infrastructure|Domain,Application"
)

foreach ($r in $refs) {
    $src, $deps = $r -split "\|"
    $srcCsproj = $existing[$src]
    if (-not $srcCsproj) { continue }
    foreach ($d in $deps -split ",") {
        $depCsproj = $existing[$d]
        if ($depCsproj) {
            dotnet add $srcCsproj reference $depCsproj --no-restore 2>$null
        }
    }
}

# --- 6. Optional: Spawn Tooling ---
if ($SpawnTooling) {
    $tool = "$SolutionName.Tooling"
    $tpath = "$Src/$tool"
    $tcsproj = "$tpath/$tool.csproj"
    if (-not (Test-Path $tcsproj)) {
        dotnet new classlib -o $tpath --name $tool --framework net9.0 --no-restore --force
        dotnet sln $SolutionFile add $tcsproj
        Write-Host "Tooling spawned: $tool" -ForegroundColor Magenta
    }
}

# --- 7. Preserve Your Scripts ---
$scriptFiles = "Get-ProjectStructure.ps1", "Get-ProjectPackages.ps1"
foreach ($f in $scriptFiles) {
    $dest = "$Scripts/$f"
    if (-not (Test-Path $dest)) {
        Write-Host "Adding script: $f" -ForegroundColor Cyan
        "# Placeholder for $f" | Out-File $dest -Encoding utf8
    }
}

# --- 8. Git ---
if (-not (Test-Path .git)) { git init }
git add .
git commit -m "[CYCLE-9] sync: align to real layout" --allow-empty

Write-Host "REALITY SYNC COMPLETE" -ForegroundColor Green
Write-Host "Your layout is now canonical. Run with -SpawnTooling to add ProjectName.Tooling" -ForegroundColor Magenta