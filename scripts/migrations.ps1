<#
.SYNOPSIS
    Manage EF Core migrations for ProjectName.

.DESCRIPTION
    Wraps `dotnet ef` commands so you can add migrations or update the database
    without typing long arguments.

.PARAMETER Action
    "add"  -> add a new migration (requires -Name)
    "update" -> apply migrations to the database

.PARAMETER Name
    The name of the migration (required for "add").
#>

param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("add", "update")]
    [string]$Action,

    [string]$Name
)

# Paths to projects
$infrastructureProject = "src/ProjectName.Infrastructure/ProjectName.Infrastructure.csproj"
$startupProject        = "src/ProjectName.OrchestrationApi/ProjectName.OrchestrationApi.csproj"

switch ($Action) {
    "add" {
        if (-not $Name) {
            Write-Error "You must supply -Name when using 'add'. Example: ./migrations.ps1 add InitialCreate"
            exit 1
        }

        Write-Host "Adding migration '$Name'..." -ForegroundColor Cyan
        dotnet ef migrations add $Name `
            --project $infrastructureProject `
            --startup-project $startupProject `
            --output-dir Persistence/Migrations
    }
    "update" {
        Write-Host "Updating database..." -ForegroundColor Cyan
        dotnet ef database update `
            --project $infrastructureProject `
            --startup-project $startupProject
    }
}
