# Port Mapping & Service Discovery

## Overview

ProjectName uses .NET Aspire's AppHost for service orchestration. When running the full application through AppHost, services are automatically assigned ports and can discover each other through Aspire's service discovery mechanism.

## Port Assignments

| Service | Development Port | Container Port | Environment Variable |
|---------|-----------------|----------------|---------------------|
| PostgreSQL | 64113 | 5432 | POSTGRES_PORT |
| pgAdmin4 | 64114 | 80 | PGADMIN_PORT |
| Redis | 6379 | 6379 | REDIS_PORT |
| OrchestrationApi | 7253 | 80 | ORCHESTRATION_API_PORT |
| PlannerService | 5196 | 80 | PLANNER_SERVICE_PORT |
| MakerService | 5151 | 80 | MAKER_SERVICE_PORT |
| CheckerService | 5219 | 80 | CHECKER_SERVICE_PORT |
| ReflectorService | 5001 | 80 | REFLECTOR_SERVICE_PORT |

## Important Caveat

When running services individually (outside of AppHost), you must handle port mapping manually:

1. **Database Connection**: The PostgreSQL port is dynamically assigned by Aspire. Use `scripts/set-db-port.ps1` to get the correct port:

```powershell
# Get PostgreSQL port and set environment variable
.\scripts\set-db-port.ps1

# This creates/updates .env file with:
POSTGRES_PORT=64113
```

2. **Service-to-Service Communication**: When services run individually, they need explicit URLs for gRPC clients:

```json
{
  "ServiceUrls": {
    "PlannerService": "https://localhost:5196",
    "MakerService": "https://localhost:5151",
    "CheckerService": "https://localhost:5219",
    "ReflectorService": "https://localhost:5001"
  }
}
```

3. **Development vs AppHost**: Port numbers differ between development and AppHost:
   - In development (individual services): Use the ports listed above
   - In AppHost: Services use internal DNS names like "projectname-plannerservice"

## Getting Port Information

```powershell
# List all Aspire container ports
docker ps --format "table {{.Names}}\t{{.Ports}}" | findstr "projectname"

# Get specific service port
docker port projectname-postgres-1
```

## Configuring Ports

1. **appsettings.Development.json**:
```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=${POSTGRES_PORT};Database=projectname;Username=postgres;Password=postgres",
    "Redis": "localhost:6379"
  }
}
```

2. **Environment Variables**:
```powershell
# Set environment variables (PowerShell)
$env:POSTGRES_PORT = "64113"
$env:PLANNER_SERVICE_URL = "https://localhost:5196"
```

3. **launchSettings.json**:
```json
{
  "profiles": {
    "ProjectName.PlannerService": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "applicationUrl": "https://localhost:5196;http://localhost:5197",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

## Port Conflict Resolution

If you encounter port conflicts:

1. **Check for processes using ports**:
```powershell
# Find process using a port
netstat -ano | findstr "5196"

# Kill process
taskkill /PID <process_id> /F
```

2. **Change ports in launchSettings.json**:
```json
{
  "profiles": {
    "ProjectName.PlannerService": {
      "applicationUrl": "https://localhost:5200;http://localhost:5201"
    }
  }
}
```

3. **Update service discovery**:
- Modify `appsettings.Development.json` in dependent services
- Update environment variables if using them
- Restart affected services

## Best Practices

1. Always use `set-db-port.ps1` when running services individually
2. Use environment variables for service URLs in development
3. Let Aspire handle port mapping in integrated mode
4. Document port changes in PR descriptions
5. Keep port assignments consistent across development team