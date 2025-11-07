# 🔧 PMCR-O Troubleshooting Guide

> **Quick Reference**: Common issues and their solutions when bootstrapping and running PMCR-O.

---

## 🚨 Bootstrap Issues

### Issue: `dotnet restore` fails with package resolution errors

**Symptoms:**
```
error NU1102: Unable to find package 'Aspire.Hosting.Ollama' with version (>= 9.5.2)
```

**Solution:**
```bash
# Ensure you're using .NET 9 SDK
dotnet --version  # Should be 9.0.x

# Clear NuGet cache
dotnet nuget locals all --clear

# Add preview package sources
dotnet nuget add source https://pkgs.dev.azure.com/dnceng/public/_packaging/dotnet9/nuget/v3/index.json

# Restore again
dotnet restore
```

---

### Issue: Aspire.Hosting.Ollama package not found

**Symptoms:**
```
Package 'Aspire.Hosting.Ollama' is not found in any NuGet source
```

**Solution:**

The Ollama integration is in preview. Update `Directory.Packages.props`:

```xml
<!-- Use the community package instead -->
<PackageVersion Include="Aspire.Hosting.Ollama" Version="9.5.0-preview.1" />
```

**Alternative**: Use generic container:

```csharp
// In AppHost Program.cs
var ollama = builder.AddContainer("ollama", "ollama/ollama")
    .WithBindMount("ollama-data", "/root/.ollama")
    .WithHttpEndpoint(port: 11434, targetPort: 11434);
```

---

### Issue: Migration fails with "relation does not exist"

**Symptoms:**
```
Npgsql.PostgresException: 42P01: relation "personas" does not exist
```

**Solution:**
```bash
# Ensure you're targeting the correct startup project
cd src/ProjectName.Infrastructure

dotnet ef migrations add InitialCreate \
  --startup-project ../ProjectName.OrchestrationApi \
  --context AppDbContext

# Apply migration
dotnet ef database update \
  --startup-project ../ProjectName.OrchestrationApi
```

---

## 🐳 Aspire Issues

### Issue: Aspire Dashboard not accessible

**Symptoms:**
```
Could not connect to http://localhost:15888
```

**Solution:**
```bash
# Check if AppHost is running
dotnet run --project src/ProjectName.AppHost/ProjectName.AppHost.csproj

# Check port conflicts
lsof -i :15888  # macOS/Linux
netstat -ano | findstr :15888  # Windows

# Try different port
export ASPIRE_DASHBOARD_PORT=16000
dotnet run --project src/ProjectName.AppHost/ProjectName.AppHost.csproj
```

---

### Issue: Services show as "Unhealthy" in Aspire Dashboard

**Symptoms:**
```
Service Status: ❌ Unhealthy
```

**Solution:**

1. **Check service logs** in Aspire Dashboard → Logs tab
2. **Verify database connection**:

```bash
# Test PostgreSQL connection
docker exec -it postgres psql -U pmcro -d pmcrodb -c "SELECT 1;"

# Check connection string in appsettings.json
cat src/ProjectName.OrchestrationApi/appsettings.Development.json
```

3. **Verify service dependencies**:

```csharp
// Ensure all services have health checks
builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString)
    .AddRedis(redisConnectionString);
```

---

### Issue: Ollama models not pulling

**Symptoms:**
```
Failed to pull model 'llama3.2': connection timeout
```

**Solution:**
```bash
# Pull models manually first
docker run -d --name ollama -p 11434:11434 ollama/ollama
docker exec -it ollama ollama pull llama3.2
docker exec -it ollama ollama pull codellama
docker exec -it ollama ollama pull qwen2.5-coder

# Verify models are available
curl http://localhost:11434/api/tags
```

**Alternative**: Use smaller models initially:

```csharp
// In AppHost Program.cs
ollama.AddModel("llama3.2:3b");  // Instead of default (7b)
```

---

## 🔌 gRPC Issues

### Issue: gRPC service connection refused

**Symptoms:**
```
Grpc.Core.RpcException: Status(StatusCode="Unavailable", Detail="failed to connect to all addresses")
```

**Solution:**

1. **Check service is running**:

```bash
# List all running services
curl http://localhost:15888/api/services

# Test gRPC reflection
grpcurl -plaintext localhost:5200 list
```

2. **Verify gRPC configuration**:

```csharp
// In service Program.cs
builder.Services.AddGrpc(options =>
{
    options.MaxReceiveMessageSize = 16 * 1024 * 1024;
    options.MaxSendMessageSize = 16 * 1024 * 1024;
});

app.MapGrpcService<YourServiceImpl>();
app.MapGrpcReflectionService();
```

3. **Check firewall/network**:

```bash
# Test port connectivity
telnet localhost 5200
nc -zv localhost 5200
```

---

### Issue: Proto file changes not reflected

**Symptoms:**
```
Method 'ExecutePlan' not found in service definition
```

**Solution:**
```bash
# Clean and rebuild Contracts project
cd src/ProjectName.Contracts
dotnet clean
dotnet build

# Rebuild consuming projects
cd ../ProjectName.PlannerService
dotnet clean
dotnet build

# Verify generated code
ls obj/Debug/net9.0/*.cs | grep -i planner
```

---

## 🧠 Semantic Kernel Issues

### Issue: Ollama endpoint not reachable from agents

**Symptoms:**
```
System.Net.Http.HttpRequestException: Connection refused (localhost:11434)
```

**Solution:**

1. **Check Ollama service discovery**:

```csharp
// In agent constructor
var ollamaEndpoint = configuration["OLLAMA_ENDPOINT"] 
    ?? configuration["services:ollama:http:0"] 
    ?? "http://localhost:11434";

_logger.LogInformation("Connecting to Ollama at {Endpoint}", ollamaEndpoint);
```

2. **Verify Aspire service reference**:

```csharp
// In AppHost Program.cs
var plannerService = builder.AddProject<Projects.ProjectName_PlannerService>("planner-service")
    .WithReference(ollama)  // ⚠️ This line is critical
    .WithEnvironment("OLLAMA_ENDPOINT", ollama.GetEndpoint("http"));
```

3. **Test Ollama directly**:

```bash
curl http://localhost:11434/api/generate \
  -d '{"model": "llama3.2", "prompt": "Hello", "stream": false}'
```

---

### Issue: SK Agent returns empty responses

**Symptoms:**
```json
{
  "content": "",
  "metadata": {}
}
```

**Solution:**

1. **Enable SK logging**:

```csharp
builder.Services.AddLogging(logging =>
{
    logging.SetMinimumLevel(LogLevel.Trace);
    logging.AddFilter("Microsoft.SemanticKernel", LogLevel.Trace);
});
```

2. **Check model compatibility**:

```csharp
// Ensure correct model for task
builder.AddOllamaChatCompletion(
    modelId: "llama3.2:latest",  // Good for reasoning
    endpoint: new Uri(ollamaEndpoint)
);

// For code generation, use:
modelId: "codellama:latest"
```

3. **Verify instructions**:

```csharp
// Ensure agent instructions are clear
_skAgent = new ChatCompletionAgent
{
    Name = "PlannerAgent",
    Instructions = """
        You are the PLANNER in a PMCR-O system.
        Output must be valid JSON.
        """,  // ⚠️ Clear, specific instructions
    Kernel = _kernel
};
```

---

## 🗄️ Database Issues

### Issue: pgvector extension not installed

**Symptoms:**
```
Npgsql.PostgresException: type "vector" does not exist
```

**Solution:**
```bash
# Connect to PostgreSQL
docker exec -it postgres psql -U pmcro -d pmcrodb

# Install pgvector extension
CREATE EXTENSION IF NOT EXISTS vector;

# Verify installation
\dx
```

---

### Issue: JSONB columns not working

**Symptoms:**
```
Cannot cast type jsonb to character varying
```

**Solution:**

Ensure Entity Framework configuration is correct:

```csharp
// In AppDbContext.OnModelCreating
modelBuilder.Entity<Persona>(entity =>
{
    entity.Property(e => e.Expertise)
        .HasColumnType("jsonb")  // ⚠️ Must be lowercase
        .HasConversion(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
            v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null)
        );
});
```

---

### Issue: Soft delete not working

**Symptoms:**
```
Deleted entities still appear in queries
```

**Solution:**

Ensure global query filter is applied:

```csharp
// In AppDbContext.OnModelCreating
modelBuilder.Entity<Persona>(entity =>
{
    entity.HasQueryFilter(e => !e.IsDeleted);  // ⚠️ Critical for soft delete
});

// To include deleted entities explicitly:
var allPersonas = await _unitOfWork.Repository<Persona>()
    .Query(p => true)
    .IgnoreQueryFilters()  // ⚠️ Bypass soft delete filter
    .ToListAsync();
```

---

## 🖥️ MCP Server Issues

### Issue: MCP Server not connecting in VS Code

**Symptoms:**
```
MCP Server 'pmcro' failed to start
```

**Solution:**

1. **Check VS Code settings**:

```json
// .vscode/settings.json
{
  "mcpServers": {
    "pmcro": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "${workspaceFolder}/src/ProjectName.McpServer/ProjectName.McpServer.csproj"
      ],
      "env": {
        "ORCHESTRATION_API_URL": "http://localhost:5100",
        "DOTNET_ENVIRONMENT": "Development"
      }
    }
  }
}
```

2. **Test MCP Server manually**:

```bash
cd src/ProjectName.McpServer
dotnet run

# Should output:
# MCP Server started. Reading from stdin...
```

3. **Check logs**:

```bash
# VS Code Output Panel → MCP: pmcro
# Or check console logs:
dotnet run --project src/ProjectName.McpServer/ProjectName.McpServer.csproj
```

---

### Issue: MCP tools not appearing in VS Code

**Symptoms:**
```
@pmcro command not recognized
```

**Solution:**

1. **Restart VS Code** after updating `settings.json`
2. **Verify MCP extension** is installed:
   - Command Palette → Extensions → Search "Model Context Protocol"
3. **Check tool registration**:

```csharp
// In McpServerHandler.ListToolsAsync()
var tools = new[]
{
    new McpTool
    {
        Name = "execute_cycle",  // ⚠️ Tool name must match
        Description = "Executes a PMCR-O cycle",
        InputSchema = new { /* ... */ }
    }
};
```

---

## 🎨 Blazor WebApp Issues

### Issue: Telerik components not rendering

**Symptoms:**
```
Component TelerikGrid could not be found
```

**Solution:**

1. **Verify Telerik license**:

```xml
<!-- In ProjectName.WebApp.csproj -->
<ItemGroup>
  <PackageReference Include="Telerik.UI.for.Blazor" />
</ItemGroup>
```

2. **Register Telerik services**:

```csharp
// In Program.cs
builder.Services.AddTelerikBlazor();
```

3. **Add Telerik CSS/JS**:

```html
<!-- In App.razor or _Layout.cshtml -->
<link rel="stylesheet" href="_content/Telerik.UI.for.Blazor/css/kendo-theme-default/all.css" />
<script src="_content/Telerik.UI.for.Blazor/js/telerik-blazor.js"></script>
```

---

## 🔍 Debugging Tips

### Enable Detailed Logging

```json
// appsettings.Development.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.SemanticKernel": "Trace",
      "Grpc": "Debug",
      "Microsoft.EntityFrameworkCore": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Trace PMCR-O Cycles

```bash
# Query Cognitive Trail
curl http://localhost:5100/api/cycles?intentId=<your-intent-id>

# Stream cycle progress
curl -N http://localhost:5100/api/orchestrator/stream?intentId=<your-intent-id>
```

### Inspect gRPC Traffic

```bash
# Install grpcurl
brew install grpcurl  # macOS
choco install grpcurl  # Windows

# List services
grpcurl -plaintext localhost:5200 list

# Describe service
grpcurl -plaintext localhost:5200 describe orchestrator.OrchestratorService

# Call method
grpcurl -plaintext -d '{"intent_id": "..."}' \
  localhost:5200 \
  orchestrator.OrchestratorService/ExecuteCycle
```

---

## 🆘 Still Stuck?

1. **Check Aspire Dashboard logs** (`http://localhost:15888`)
2. **Review Cognitive Trail** in PostgreSQL:
   ```sql
   SELECT * FROM cycles ORDER BY timestamp DESC LIMIT 10;
   ```
3. **Enable SK tracing**:
   ```csharp
   builder.Services.AddLogging(l => l.SetMinimumLevel(LogLevel.Trace));
   ```
4. **Search issues**: [GitHub Issues](https://github.com/yourusername/pmcro-strange-loop/issues)
5. **Contact support**: your.email@company.com

---

<p align="center">
  <em>Remember: In PMCR-O, failures are manifestations — opportunities for cognitive ascent.</em>
</p>
