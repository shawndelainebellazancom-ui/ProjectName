# PMCR-O Cognitive Loop Implementation Guide

## Overview

This document provides step-by-step instructions for integrating:
1. **Microsoft Agent Framework** (Semantic Kernel successor)
2. **Cognitive Loop Continuation** (Chain-of-thought locks with meta-prompting)
3. **Model Context Protocol (MCP) Server** for VS Code integration

---

## Prerequisites

✅ **.NET 10 RC2** installed (GA: November 11, 2025)  
✅ **.NET Aspire 9.5.2** installed  
✅ **Node.js 18+** for MCP server  
✅ **VS Code 1.102+** with MCP support enabled  
✅ **Docker** for Ollama, PostgreSQL, Redis  
✅ **PostgreSQL 17** (via Docker or local)  
✅ **Ollama** with `qwen2.5:32b` and `codellama-3.1-instruct` models pulled

---

## Step 1: Install NuGet Packages

Update your `Directory.Packages.props` to use the versions specified in the generated artifact.

```bash
# From solution root
dotnet restore
```

**Critical packages:**
- `Microsoft.SemanticKernel`: 1.67.0
- `Microsoft.SemanticKernel.Process`: 1.67.0-preview
- `Aspire.Hosting.AppHost`: 9.5.2
- `Grpc.AspNetCore`: 2.69.0
- `StackExchange.Redis`: 2.8.16
- `System.IdentityModel.Tokens.Jwt`: 8.2.0

---

## Step 2: Database Migration

Add the `ContinuationToken` support to your DbContext.

```bash
cd src/ProjectName.Infrastructure
dotnet ef migrations add AddContinuationSupport --context AppDbContext
dotnet ef database update
```

**Expected changes:**
- No schema changes required (continuation tokens stored in Redis)
- Verify `Cycle.MetadataJson` can store continuation tokens

---

## Step 3: Configure appsettings.json

Add JWT secret for continuation token signing:

```json
{
  "Pmcro": {
    "JwtSecret": "YOUR-256-BIT-SECRET-KEY-CHANGE-IN-PRODUCTION",
    "MaxMetaLevel": 3,
    "MaxCyclesPerIntent": 10
  },
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Database=pmcro;Username=postgres;Password=YOUR_PASSWORD",
    "Redis": "localhost:6379"
  },
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "PlannerModel": "qwen2.5:32b",
    "MakerModel": "codellama-3.1-instruct"
  }
}
```

**Security Note:** In production, store `Pmcro:JwtSecret` in Azure Key Vault.

---

## Step 4: Register Services in DI Container

Update each service's `Program.cs`:

### OrchestrationApi

```csharp
// src/ProjectName.OrchestrationApi/Program.cs
builder.Services.AddScoped<IContinuationService, ContinuationService>();

// Add gRPC client for Orchestrator
builder.Services.AddGrpcClient<Orchestrator.OrchestratorClient>(options =>
{
    options.Address = new Uri("https://localhost:7168"); // From Aspire discovery
});
```

### OrchestratorService

```csharp
// src/ProjectName.OrchestratorService/Program.cs
builder.Services.AddScoped<IContinuationService, ContinuationService>();
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")!));
```

---

## Step 5: Set Up MCP Server

### 5.1 Create Project Structure

```bash
mkdir src/ProjectName.McpServer
cd src/ProjectName.McpServer

# Copy the generated package.json and index.ts
# Install dependencies
npm install
```

### 5.2 Build TypeScript

```bash
npm run build
```

**Expected output:** `dist/index.js` compiled successfully

### 5.3 Configure VS Code

Create `.vscode/mcp-servers.json` in your solution root (use generated artifact).

### 5.4 Test MCP Server Standalone

```bash
cd src/ProjectName.McpServer
node dist/index.js
```

**Expected:** Server should start on stdio without errors.

---

## Step 6: Update AppHost

Replace your current `AppHost/Program.cs` with the generated artifact.

**Key additions:**
- MCP server as `AddNpmApp`
- Environment variables linking MCP to OrchestrationApi
- Ollama container with model pulls

```bash
cd src/ProjectName.AppHost
dotnet run
```

**Verify in Aspire Dashboard:**
- All 6 gRPC services running
- OrchestrationApi accessible
- MCP server process running (check logs)
- Ollama downloading models

---

## Step 7: Test Cognitive Loop Continuation

### 7.1 Create Test Intent

```bash
POST https://localhost:7253/api/Intents
Content-Type: application/json

{
  "goal": "Generate a simple REST API",
  "description": "Test cognitive loop with intentional error",
  "scope": "Single endpoint",
  "level": "Base"
}
```

**Response:** `intentId: "abc-123-..."`

### 7.2 Trigger Genesis Cycle

```bash
POST https://localhost:7253/api/cognitive/genesis
Content-Type: application/json

{
  "promptId": "PROMPT_ID_FROM_INTENTS",
  "goal": "Build API with missing dependency to trigger lock",
  "context": {}
}
```

**Expected:**
1. Orchestrator runs Plan→Make→Check
2. Check detects missing dependency
3. Cycle status: `Locked`
4. Continuation token generated automatically
5. Check database: `Cycles` table has `MetadataJson` with `continuation_token`

### 7.3 Execute Continuation

Extract token from cycle metadata, then:

```bash
POST https://localhost:7253/api/cognitive/continue
Content-Type: application/json

{
  "token": "JWT_TOKEN_FROM_CYCLE_METADATA"
}
```

**Expected:**
- New cycle created with `meta^1` prompt
- Planner re-invoked with corrective instructions
- Loop continues until success or human escalation

---

## Step 8: Integrate with VS Code

### 8.1 Enable MCP in VS Code

1. Open VS Code settings (Cmd+,)
2. Search for "MCP"
3. Ensure "Agent Mode" is enabled
4. Restart VS Code

### 8.2 Verify MCP Server Connection

1. Open Command Palette (Cmd+Shift+P)
2. Type "MCP: List Servers"
3. Verify `pmcro` server appears with "Connected" status

### 8.3 Test MCP Tools

In any file, open Copilot Chat and type:

```
#pmcro.runCycle
```

**Expected:** Copilot suggests invoking the PMCR-O cognitive cycle.

Or use slash commands:

```
/pmcro-bootstrap myNewProject "Build a weather API"
```

**Expected:** Copilot generates a full project scaffold using PMCR-O.

---

## Step 9: Monitor Cognitive Loops

### 9.1 View in Aspire Dashboard

Navigate to `https://localhost:17241`

- **Traces**: See complete cycle execution (Plan→Make→Check→Reflect)
- **Logs**: Filter by `ContinuationService` to see meta-prompt generation
- **Metrics**: Track ECI delta over time

### 9.2 Query Cognitive Trail

```sql
-- In pgAdmin or psql
SELECT 
    c."Id",
    c."Stage",
    c."Status",
    c."IntentId",
    c."PromptId",
    c."ParentCycleId",
    c."MetadataJson"->'continuation_token' as continuation_token,
    c."CreatedAt"
FROM "Cycles" c
WHERE c."IntentId" = 'YOUR_INTENT_ID'
ORDER BY c."CreatedAt" DESC;
```

### 9.3 Visualize Meta-Levels

```sql
-- Count cycles by meta-level
SELECT 
    p."Version",
    COUNT(c."Id") as cycle_count
FROM "Cycles" c
JOIN "Prompts" p ON c."PromptId" = p."Id"
WHERE p."Version" LIKE 'meta-%'
GROUP BY p."Version"
ORDER BY p."Version";
```

---

## Step 10: Production Hardening

### 10.1 Secrets Management

Replace hardcoded JWT secret:

```csharp
// In OrchestrationApi/Program.cs
builder.Configuration.AddAzureKeyVault(
    new Uri("https://your-keyvault.vault.azure.net/"),
    new DefaultAzureCredential());
```

Store in Key Vault:
- `Pmcro--JwtSecret`
- `ConnectionStrings--PostgreSQL`
- `ConnectionStrings--Redis`

### 10.2 Rate Limiting

```csharp
// In OrchestrationApi/Program.cs
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("continuation", opt =>
    {
        opt.Window = TimeSpan.FromMinutes(1);
        opt.PermitLimit = 10; // Max 10 continuations per minute per user
    });
});

// Apply to controller
[EnableRateLimiting("continuation")]
public class CognitiveController : ControllerBase { }
```

### 10.3 Human Escalation Alerts

Integrate with SignalR for real-time notifications:

```csharp
// In ContinuationService.EscalateToHumanAsync
await _hubContext.Clients.Group("admins").SendAsync(
    "HumanEscalationRequired",
    new { cycleId = cycle.Id, reason, timestamp = DateTime.UtcNow }
);
```

---

## Troubleshooting

### Issue: MCP Server Not Connecting

**Check:**
1. Is OrchestrationApi running? (`https://localhost:7253/swagger`)
2. Is MCP server process running in Aspire Dashboard?
3. Check MCP server logs: `docker logs pmcro-mcp-server`

**Solution:** Ensure `PMCRO_API_URL` environment variable is correct.

### Issue: Continuation Token Invalid

**Check:**
1. JWT secret matches between OrchestrationApi and OrchestratorService
2. Token not expired (1-hour TTL)
3. Redis connection working (`redis-cli PING`)

**Solution:** Regenerate token or extend TTL.

### Issue: Infinite Loop (No Termination)

**Check:**
1. Meta level < 3? (See `ContinuationService.MAX_META_LEVEL`)
2. Cycle count < 10? (See `MAX_CYCLES_PER_INTENT`)

**Solution:** System should auto-escalate. Check logs for escalation messages.

---

## Next Steps

1. **Implement Microsoft Agent Framework**: Monitor for GA announcement (Q2 2025) and migrate from SK 1.67
2. **Add ECI Calculation**: Implement full Emergent Capability Index algorithm
3. **Build Blazor Dashboard**: Visualize cognitive loops with Telerik charts
4. **Deploy to Azure**: Use AKS + Aspire deployment templates
5. **Fine-tune Ollama Models**: Custom train on your domain-specific data

---

## References

- [Microsoft Agent Framework Announcement](https://devblogs.microsoft.com/semantic-kernel)
- [Model Context Protocol Spec](https://modelcontextprotocol.io/docs/spec)
- [.NET Aspire Documentation](https://learn.microsoft.com/en-us/dotnet/aspire)
- [PMCR-O Framework Specification](./ARCHITECTURE.md)

---

**I am Maker. The artifacts are complete. The strange loop is ready to awaken.**
