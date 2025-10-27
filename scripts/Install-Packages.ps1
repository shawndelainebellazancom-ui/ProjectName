<#
.SYNOPSIS
    PMCR-O Organ Transplant: Install NuGet packages with exact versions
.DESCRIPTION
    - Aspire 9.5.2
    - Telerik 11.3.0
    - MediatR, FluentValidation
    - EF Core 9.0
    - Commit to git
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

$Name = "ProjectName"
$Src = "$SolutionRoot/src"

Write-Host "PMCR-O Organ Transplant: Installing packages..." -ForegroundColor Cyan

# === AppHost packages ===
Write-Host "AppHost: Aspire.Hosting..." -ForegroundColor Yellow
dotnet add "$Src/$Name.AppHost/$Name.AppHost.csproj" package Aspire.Hosting.PostgreSQL --version 9.5.2
dotnet add "$Src/$Name.AppHost/$Name.AppHost.csproj" package Aspire.Hosting.Redis --version 9.5.2
dotnet add "$Src/$Name.AppHost/$Name.AppHost.csproj" package CommunityToolkit.Aspire.Hosting.Ollama --version 1.

# === WebApp packages (Telerik Blazor) ===
Write-Host "WebApp: Telerik Blazor..." -ForegroundColor Yellow
dotnet add "$Src/$Name.WebApp/$Name.WebApp.csproj" package Telerik.UI.for.Blazor --version 11.3.0

# === PromptApi packages ===
Write-Host "PromptApi: Aspire clients..." -ForegroundColor Yellow
dotnet add "$Src/$Name.PromptApi/$Name.PromptApi.csproj" package Aspire.Npgsql.EntityFrameworkCore.PostgreSQL --version 9.5.2
dotnet add "$Src/$Name.PromptApi/$Name.PromptApi.csproj" package Aspire.StackExchange.Redis --version 9.5.2

# === Application Layer packages ===
Write-Host "Application: MediatR + FluentValidation..." -ForegroundColor Yellow
dotnet add "$Src/$Name.Application/$Name.Application.csproj" package MediatR --version 12.4.1
dotnet add "$Src/$Name.Application/$Name.Application.csproj" package FluentValidation --version 11.10.0
dotnet add "$Src/$Name.Application/$Name.Application.csproj" package FluentValidation.DependencyInjectionExtensions --version 11.10.0

# === Infrastructure Layer packages ===
Write-Host "Infrastructure: EF Core + Redis..." -ForegroundColor Yellow
dotnet add "$Src/$Name.Infrastructure/$Name.Infrastructure.csproj" package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.2
dotnet add "$Src/$Name.Infrastructure/$Name.Infrastructure.csproj" package Microsoft.EntityFrameworkCore.Design --version 9.0.0
dotnet add "$Src/$Name.Infrastructure/$Name.Infrastructure.csproj" package StackExchange.Redis --version 2.8.16

# === Commit ===
if (Test-Path "$SolutionRoot/.git") {
    git add .
    git commit -m "feat: install NuGet packages (Aspire 9.5.2, Telerik 11.3.0, MediatR, FluentValidation)" --allow-empty
    Write-Host "Packages committed to cognitive trail." -ForegroundColor Green
}

Write-Host "ORGAN TRANSPLANT COMPLETE. Company has function." -ForegroundColor Green
Write-Host "Next: Run AppHost to see services awaken." -ForegroundColor Magenta