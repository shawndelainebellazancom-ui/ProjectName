# ===================================================================
# PostgreSQL Data Volume Recovery Script for .NET Aspire
# Execution Context: PowerShell (Windows)
# Purpose: Destroy corrupted PostgreSQL volume and reinitialize
# ===================================================================

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "PMCR-O PostgreSQL Volume Reset" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Stop all Aspire services
Write-Host "[1/5] Stopping .NET Aspire orchestration..." -ForegroundColor Yellow
Write-Host "Action: Press CTRL+C in your Aspire terminal or close VS Code debugger." -ForegroundColor White
Write-Host "Waiting for manual confirmation..." -ForegroundColor White
Read-Host "Press ENTER after you have stopped the Aspire AppHost"

# Step 2: Identify the corrupted PostgreSQL container
Write-Host ""
Write-Host "[2/5] Identifying PostgreSQL containers..." -ForegroundColor Yellow
$postgresContainers = docker ps -a --filter "ancestor=ankane/pgvector" --format "{{.ID}} {{.Names}} {{.Status}}"

if ($postgresContainers) {
    Write-Host "Found PostgreSQL containers:" -ForegroundColor Green
    Write-Host $postgresContainers -ForegroundColor White
} else {
    Write-Host "No PostgreSQL containers found. They may already be removed." -ForegroundColor Yellow
}

# Step 3: Force remove PostgreSQL containers
Write-Host ""
Write-Host "[3/5] Force removing PostgreSQL containers..." -ForegroundColor Yellow
docker ps -a --filter "ancestor=ankane/pgvector" -q | ForEach-Object {
    if ($_) {
        Write-Host "Removing container: $_" -ForegroundColor White
        docker rm -f $_ 2>$null
    }
}

# Step 4: Identify and remove PostgreSQL data volumes
Write-Host ""
Write-Host "[4/5] Identifying PostgreSQL data volumes..." -ForegroundColor Yellow
$postgresVolumes = docker volume ls --filter "name=postgres" --format "{{.Name}}"

if ($postgresVolumes) {
    Write-Host "Found volumes:" -ForegroundColor Green
    $postgresVolumes | ForEach-Object { Write-Host "  - $_" -ForegroundColor White }
    
    Write-Host ""
    Write-Host "WARNING: This will DELETE all PostgreSQL data!" -ForegroundColor Red
    $confirmation = Read-Host "Type 'DELETE' to confirm volume removal"
    
    if ($confirmation -eq "DELETE") {
        Write-Host "Removing volumes..." -ForegroundColor Yellow
        $postgresVolumes | ForEach-Object {
            Write-Host "Deleting volume: $_" -ForegroundColor White
            docker volume rm $_ 2>$null
        }
        Write-Host "Volume removal complete." -ForegroundColor Green
    } else {
        Write-Host "Volume removal cancelled." -ForegroundColor Yellow
        exit 0
    }
} else {
    Write-Host "No PostgreSQL volumes found." -ForegroundColor Yellow
}

# Step 5: Clean orphaned resources
Write-Host ""
Write-Host "[5/5] Cleaning Docker orphaned resources..." -ForegroundColor Yellow
docker system prune -f --volumes 2>$null
Write-Host "Cleanup complete." -ForegroundColor Green

# Final instructions
Write-Host ""
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "Recovery Complete" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "1. Restart your .NET Aspire AppHost (F5 in VS Code)" -ForegroundColor White
Write-Host "2. PostgreSQL will initialize with a fresh, uncorrupted volume" -ForegroundColor White
Write-Host "3. Entity Framework migrations will run automatically" -ForegroundColor White
Write-Host ""
Write-Host "Press ENTER to exit..." -ForegroundColor Gray
Read-Host