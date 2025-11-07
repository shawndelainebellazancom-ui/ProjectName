# Database Seeding Guide

## Overview

ProjectName uses Entity Framework Core with PostgreSQL for data persistence. This guide explains how to seed the database with initial data using either:
1. The `ProjectName.Tools.Seed` tool (recommended)
2. Manual SQL insertion (fallback method)

## Method 1: Using the Seeder Tool

### Prerequisites
- AppHost running (for PostgreSQL container)
- Correct PostgreSQL port set (use `set-db-port.ps1`)
- Database migrations applied

### Steps

1. **Get PostgreSQL Port**
```powershell
.\scripts\set-db-port.ps1
```

2. **Apply Migrations**
```powershell
cd src/ProjectName.Infrastructure
dotnet ef database update
```

3. **Run Seeder**
```powershell
cd ../ProjectName.Tools.Seed
dotnet run
```

### Expected Output
```
Seeding database...
Created Intent: "Generate REST API" (ID: ...)
Created Prompt: "API Generator" (ID: ...)
Created Persona: "Planner" (ID: ...)
Seeding complete!
```

### Troubleshooting

If you see `FileNotFoundException` for Entity Framework assemblies:
1. Verify package references in `ProjectName.Tools.Seed.csproj`:
```xml
<ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.9" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Relational" Version="9.0.9" />
    <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="9.0.4" />
</ItemGroup>
```

2. Enable copying local assemblies:
```xml
<PropertyGroup>
    <CopyLocalLockFileAssemblies>true</CopyLocalLockFileAssemblies>
</PropertyGroup>
```

## Method 2: Manual SQL Insertion (Fallback)

If the seeder tool isn't working, you can insert data directly using psql:

1. **Connect to PostgreSQL Container**
```powershell
# Get container ID
$containerId = docker ps --filter "name=projectname-postgres" --format "{{.ID}}"

# Run psql
docker exec -it $containerId psql -U postgres -d projectname
```

2. **Insert Test Data**
```sql
-- Insert Intent
INSERT INTO "Intents" (
    "Id", "Goal", "Description", "Scope", "Level", 
    "CreatedAt", "UpdatedAt", "IsDeleted"
) VALUES (
    '11111111-1111-1111-1111-111111111111',
    'Generate REST API',
    'Create a simple REST API with CRUD operations',
    'Base',
    'Implementation',
    CURRENT_TIMESTAMP,
    CURRENT_TIMESTAMP,
    false
);

-- Insert Prompt
INSERT INTO "Prompts" (
    "Id", "IntentId", "PersonaId", "DisplayName", 
    "CompiledPrompt", "Version", "ExecutionCount",
    "CreatedAt", "UpdatedAt", "IsDeleted"
) VALUES (
    '22222222-2222-2222-2222-222222222222',
    '11111111-1111-1111-1111-111111111111',
    NULL,
    'API Generator',
    '@intent { goal: "Generate REST API" }',
    '1.0.0',
    0,
    CURRENT_TIMESTAMP,
    CURRENT_TIMESTAMP,
    false
);
```

3. **Verify Data**
```sql
-- Check Intents
SELECT * FROM "Intents";

-- Check Prompts
SELECT * FROM "Prompts";
```

## Verifying the Seed

After seeding (either method), test the data:

1. **Check API Endpoint**
```powershell
# Get Intents
curl https://localhost:7253/api/intents

# Get specific Intent
curl https://localhost:7253/api/intents/11111111-1111-1111-1111-111111111111

# Get Prompts
curl https://localhost:7253/api/prompts
```

2. **Trigger PMCR-O Cycle**
```powershell
# Start a cycle with the seeded prompt
curl -X POST https://localhost:7253/api/cognitive/genesis `
  -H "Content-Type: application/json" `
  -d '{
    "promptId": "22222222-2222-2222-2222-222222222222",
    "goal": "Generate API endpoints",
    "context": {}
  }'
```

## Data Model

The seeder creates these essential entities:

1. **Intent**: Represents a high-level goal
```csharp
public class Intent
{
    public Guid Id { get; set; }
    public string Goal { get; set; }
    public string Description { get; set; }
    public string Scope { get; set; }
    public string Level { get; set; }
}
```

2. **Prompt**: Represents a specific task
```csharp
public class Prompt
{
    public Guid Id { get; set; }
    public Guid IntentId { get; set; }
    public Guid? PersonaId { get; set; }
    public string DisplayName { get; set; }
    public string CompiledPrompt { get; set; }
    public string Version { get; set; }
    public int ExecutionCount { get; set; }
}
```

## Best Practices

1. Always use the seeder tool for consistent data
2. Keep seed data in source control (SQL scripts as backup)
3. Use GUIDs from a known range for test data
4. Include representative data for all entity types
5. Validate seeded data through API endpoints
6. Document any manual SQL modifications