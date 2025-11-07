# ProjectName

## Self-Referential CRUD Architecture for Cognitive Prompts

A .NET Aspire 9.5.2 + Telerik Blazor 11.3.0 application that manages AI prompts as first-class entities, implementing a PMCR-O cognitive loop for autonomous prompt evolution.

## Architecture
- **PMCR-O Cognitive Loop**: Planner → Maker → Checker → Reflector → Optimizer
- **Clean Architecture**: 7-layer design with Generic Repository + Unit of Work
- **Tech Stack**: .NET 9.0, PostgreSQL 17, Redis, Ollama, Telerik UI for Blazor

## Prerequisites
- **.NET 9.0 SDK** (currently RC2, GA on November 11, 2025)
- **.NET Aspire Workload** version 9.5.2: `dotnet workload install aspire`
- **Docker** for PostgreSQL, Redis, and Ollama containers
- **Ollama** with models:
  - `qwen2.5:32b` for planning
  - `codellama-3.1-instruct` for code generation
- **Visual Studio Code** (optional, for development)
- **pgAdmin4** (optional, for database management)

## Project Structure
```
ProjectName/
├── src/                          # Source code
│   ├── ProjectName.AppHost/      # .NET Aspire host
│   ├── ProjectName.Application/  # Application layer
│   ├── ProjectName.Domain/       # Domain layer
│   ├── ProjectName.Infrastructure/ # Infrastructure layer
│   ├── ProjectName.OrchestrationApi/ # REST API
│   ├── ProjectName.OrchestratorService/ # gRPC service
│   ├── ProjectName.PlannerService/ # gRPC service
│   ├── ProjectName.MakerService/ # gRPC service
│   ├── ProjectName.CheckerService/ # gRPC service
│   └── ProjectName.ReflectorService/ # gRPC service
├── test/                        # Unit & Integration tests
├── docs/                        # Documentation
├── scripts/                     # Utility scripts
└── design-assets/              # Telerik themes & design files
```

## Quick Start

### 1. Clone & Build
```powershell
# Clone repository
git clone https://github.com/shawndelainebellazancom-ui/ProjectName.git
cd ProjectName

# Restore dependencies
dotnet restore

# Build solution
dotnet build
```

### 2. Configure Environment
```powershell
# Set required environment variables
$env:ASPIRE_ALLOW_UNSECURED_TRANSPORT = "true"
$env:ASPNETCORE_ENVIRONMENT = "Development"

# Run database port setup script (creates .env file)
.\scripts\set-db-port.ps1
```

### 3. Initialize Database
```powershell
# Ensure the AppHost is running for PostgreSQL container
dotnet run --project src/ProjectName.AppHost

# In another terminal, run migrations
dotnet ef database update --project src/ProjectName.Infrastructure

# Seed initial data
dotnet run --project src/ProjectName.Tools.Seed
```

### 4. Start Services
```powershell
# Start all services (--watch for development)
dotnet run --project src/ProjectName.AppHost --watch
```

Access points:
- Aspire Dashboard: https://localhost:17241
- Orchestration API: https://localhost:7253
- PlannerService: https://localhost:5196
- MakerService: https://localhost:5151
- CheckerService: https://localhost:5219
- ReflectorService: https://localhost:5001
- pgAdmin4: http://localhost:64114

### 5. Verify Setup
```powershell
# Check service health
curl https://localhost:7253/health

# List seeded intents
curl https://localhost:7253/api/intents

# Test PMCR-O cycle
curl -X POST https://localhost:7253/api/cognitive/genesis `
  -H "Content-Type: application/json" `
  -d '{"promptId":"YOUR_PROMPT_ID","goal":"Test cycle"}'
```

## Development Workflow

### Adding Migrations
```powershell
cd src/ProjectName.Infrastructure
dotnet ef migrations add YourMigrationName
dotnet ef database update
```

### Running Tests
```powershell
dotnet test
```

### Ports & Service Discovery

The Aspire AppHost maps the following default ports:

| Service | Development Port | Container Port |
|---------|-----------------|----------------|
| PostgreSQL | 64113 | 5432 |
| pgAdmin4 | 64114 | 80 |
| Redis | 6379 | 6379 |
| OrchestrationApi | 7253 | 80 |
| PlannerService | 5196 | 80 |
| MakerService | 5151 | 80 |
| CheckerService | 5219 | 80 |
| ReflectorService | 5001 | 80 |

**Important**: When running services individually (outside AppHost), use the `scripts/set-db-port.ps1` to get the correct PostgreSQL port.

## Troubleshooting

### Common Issues

1. **Port Conflicts**
   ```powershell
   # List processes using ports
   netstat -ano | findstr "7253"
   # Kill process if needed
   taskkill /PID <process_id> /F
   ```

2. **Database Connection Issues**
   - Check PostgreSQL container: `docker ps`
   - Verify port mapping: `docker port projectname-postgres-1`
   - Test connection: `psql -h localhost -p 64113 -U postgres`

3. **Locked DLLs**
   ```powershell
   # List processes locking DLLs
   Get-Process | Where-Object { $_.ProcessName -like '*dotnet*' } | Select-Object Id, ProcessName
   # Stop processes
   Stop-Process -Name "dotnet" -Force
   ```

### Getting Logs
```powershell
# View Aspire container logs
docker logs projectname-postgres-1
docker logs projectname-redis-1

# View service logs
dotnet run --project src/ProjectName.AppHost -- --verbose
```

## Contributing
1. Create a feature branch: `git checkout -b feature/your-feature`
2. Make changes & commit: `git commit -am "feat: your feature"`
3. Push changes: `git push origin feature/your-feature`
4. Create a Pull Request

## License
MIT License - See LICENSE file
EOF

# Add and commit
git add .
git commit -m "chore: initialize repository with README and .gitignore"

# Create development branch
git checkout -b development
git push -u origin development

# Create feature branch for initial setup
git checkout -b feature/initial-setup