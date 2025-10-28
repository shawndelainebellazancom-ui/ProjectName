# scripts/Setup-Migrations.ps1
<#
.SYNOPSIS
    Creates EF Core initial migration for ProjectName
.PARAMETER SolutionRoot
    Path to solution root
#>
param(
    [Parameter(Mandatory)]
    [string]$SolutionRoot
)

$ErrorActionPreference = "Stop"
$SolutionRoot = (Resolve-Path $SolutionRoot).Path
Set-Location $SolutionRoot

$InfraProject = "src/ProjectName.Infrastructure/ProjectName.Infrastructure.csproj"
$ApiProject = "src/ProjectName.PromptApi/ProjectName.PromptApi.csproj"

Write-Host "PMCR-O Migrations: Setting up EF Core..." -ForegroundColor Cyan

# 1. Install EF Core Tools (if not installed)
Write-Host "Installing dotnet-ef..." -ForegroundColor Yellow
dotnet tool install --global dotnet-ef  2>$null
dotnet tool update --global dotnet-ef 

# 2. Create Initial Migration
Write-Host "Creating initial migration..." -ForegroundColor Yellow
dotnet ef migrations add InitialCreate `
    --project $InfraProject `
    --startup-project $ApiProject `
    --context AppDbContext `
    --output-dir Data/Migrations

# 3. Generate SQL Script (optional)
Write-Host "Generating SQL script..." -ForegroundColor Yellow
dotnet ef migrations script `
    --project $InfraProject `
    --startup-project $ApiProject `
    --context AppDbContext `
    --output "src/ProjectName.Infrastructure/Data/Migrations/InitialCreate.sql"

# 4. Git Commit
if (Test-Path .git) {
    git add .
    git commit -m "[CYCLE-23] feat: add EF Core migrations for PMCR-O domain model" --allow-empty
}

Write-Host "MIGRATIONS COMPLETE." -ForegroundColor Green
Write-Host "Run AppHost to auto-apply migrations on startup." -ForegroundColor Magenta