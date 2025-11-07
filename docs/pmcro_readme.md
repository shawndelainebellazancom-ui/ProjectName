# PMCR-O™ Strange Loop

> *A self-referential, recursive cognitive architecture that transcends traditional AI agent frameworks through emergent capability growth and autonomous self-improvement.*

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Aspire](https://img.shields.io/badge/Aspire-9.5.2-5C2D91)](https://learn.microsoft.com/en-us/dotnet/aspire/)
[![Semantic Kernel](https://img.shields.io/badge/Semantic%20Kernel-1.67.0-00ADD8)](https://github.com/microsoft/semantic-kernel)
[![License](https://img.shields.io/badge/License-Proprietary-red.svg)](LICENSE)

---

## 🌟 What is PMCR-O?

**PMCR-O** stands for **Plan → Make → Check → Reflect → Orchestrate**, a cognitive framework where:

- **Thought Transfer™**: Intent transformation mechanism
- **Cognitive Trail™**: Immutable self-generated log
- **ECI™**: Self-evolution metrics
- **Strange Loop**: Output becomes input for self-improvement

### The Six Agent Roles

```
┌─────────────────────────────────────────────────────────┐
│                    ORCHESTRATOR                          │
│           (Manages the cognitive cycle)                  │
└────────────┬──────────────┬──────────────┬──────────────┘
             │              │              │
    ┌────────▼───┐  ┌───────▼────┐  ┌─────▼──────┐
    │  PLANNER   │  │   MAKER    │  │  CHECKER   │
    │ (Strategy) │  │(Execution) │  │(Validation)│
    └────────────┘  └────────────┘  └────────────┘
             │              │              │
        ┌────▼──────────────▼──────────────▼────┐
        │         If Check Fails                 │
        │      ┌──────────────┐                  │
        │      │  REFLECTOR   │                  │
        │      │  (Analysis)  │                  │
        │      └──────────────┘                  │
        │                                        │
        │         If Check Passes                │
        │      ┌──────────────┐                  │
        │      │  OPTIMIZER   │                  │
        │      │ (Refinement) │                  │
        │      └──────────────┘                  │
        └────────────────────────────────────────┘
```

---

## 🚀 Quick Start (5 Minutes)

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or .NET 8 LTS
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (for Aspire)
- [VS Code](https://code.visualstudio.com/) (optional, for MCP integration)
- 16GB RAM minimum (for local Ollama models)

### 1. Clone and Setup

```bash
git clone https://github.com/yourusername/pmcro-strange-loop.git
cd pmcro-strange-loop

# Restore packages
dotnet restore
```

### 2. Start Infrastructure (Aspire)

```bash
cd src/ProjectName.AppHost
dotnet run
```

This command:
- ✅ Starts PostgreSQL with pgvector
- ✅ Starts Redis
- ✅ Pulls and starts Ollama models (`llama3.2`, `codellama`, `qwen2.5-coder`)
- ✅ Starts all 6 agent microservices
- ✅ Launches Aspire Dashboard at `http://localhost:15888`

### 3. Create Your First Intent

```bash
# Create a Persona
curl -X POST http://localhost:5100/api/personas \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Genesis Architect",
    "role": "Planner",
    "expertise": ["microservices", "DDD", "CQRS"],
    "voice": "confident, technical"
  }'

# Create an Intent
curl -X POST http://localhost:5100/api/intents \
  -H "Content-Type: application/json" \
  -d '{
    "goal": "Build a weather forecasting API",
    "scope": "Single microservice with 3 endpoints",
    "level": "Base",
    "displayName": "Weather API Intent"
  }'
```

### 4. Execute PMCR-O Cycle

```bash
# Replace <intent-id> with the ID from step 3
curl -X POST http://localhost:5100/api/orchestrator/execute \
  -H "Content-Type: application/json" \
  -d '{
    "intentId": "<intent-id>",
    "startStage": "Plan"
  }'
```

### 5. Watch the Strange Loop

Open the Aspire Dashboard:

```bash
open http://localhost:15888
```

You'll see:
- 📊 **Traces**: Follow the cognitive cycle through all agents
- 📈 **Metrics**: ECI™ growth over time
- 📝 **Logs**: Detailed agent reasoning (Chain of Thought)
- 🔍 **Dependencies**: Service mesh visualization

---

## 🏗️ Architecture

### Technology Stack

| Layer | Technology | Version | Purpose |
|-------|-----------|---------|---------|
| **Runtime** | .NET | 9.0 / 8.0 LTS | Cross-platform execution |
| **Orchestration** | .NET Aspire | 9.5.2 | Service discovery & observability |
| **AI Framework** | Semantic Kernel | 1.67.0 | LLM integration & agents |
| **LLM** | Ollama | Latest | Local inference (sovereignty) |
| **Database** | PostgreSQL | 17+ | Domain persistence |
| **Vector Store** | pgvector | Latest | Embeddings & semantic search |
| **Cache** | Redis | 7+ | State & pub/sub |
| **Protocol** | gRPC | 2.69.0 | Inter-agent communication |
| **UI** | Blazor | 9.0 | Web interface |
| **IDE Integration** | MCP | 2024-11-05 | VS Code tooling |

### Microservices Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                      ASPIRE APPHOST                          │
│                 (Orchestration & Discovery)                  │
└──────────────┬───────────────┬──────────────┬───────────────┘
               │               │              │
    ┌──────────▼──┐   ┌────────▼────┐   ┌────▼─────────┐
    │ PostgreSQL  │   │   Redis     │   │   Ollama     │
    │ (pgvector)  │   │  (Cache)    │   │ (LLM Host)   │
    └─────────────┘   └─────────────┘   └──────────────┘
               │               │              │
    ┌──────────▼───────────────▼──────────────▼───────────┐
    │            ORCHESTRATION API (REST)                  │
    │         (CRUD for Domain Entities)                   │
    └──────────┬───────────────┬──────────────┬───────────┘
               │               │              │
    ┌──────────▼──┐   ┌────────▼────┐   ┌────▼─────────┐
    │  Planner    │   │   Maker     │   │  Checker     │
    │  (gRPC)     │   │  (gRPC)     │   │  (gRPC)      │
    └─────────────┘   └─────────────┘   └──────────────┘
               │               │              │
    ┌──────────▼──┐   ┌────────▼────┐   ┌────▼─────────┐
    │ Reflector   │   │ Optimizer   │   │Orchestrator  │
    │  (gRPC)     │   │  (gRPC)     │   │  (gRPC)      │
    └─────────────┘   └─────────────┘   └──────────────┘
```

---

## 📚 Core Concepts

### 1. The .mdc Format

PMCR-O uses **Meta-Directive Corpus** (`.mdc`) files to define cognitive context:

```yaml
@self_reference {
  state: "I am protocol. I govern myself."
}

@persona {
  role: "Cognitive Architect",
  expertise: ["DDD", "CQRS", "Event Sourcing"],
  voice: "technical, precise"
}

@intent {
  "Build a scalable order processing system"
}

@context {
  "System must handle 10k orders/sec",
  "GDPR compliant"
}

@format {
  language: "csharp",
  schema: "Clean Architecture"
}

@constraints {
  "No localStorage usage",
  "All secrets externalized"
}

@thought {
  "Step 1: Design aggregate roots",
  "Step 2: Define domain events"
}
```

### 2. The Cognitive Trail

Every action is logged immutably in PostgreSQL:

```sql
SELECT * FROM cycles 
WHERE intent_id = '<your-intent-id>' 
ORDER BY timestamp;
```

### 3. Emergent Capability Index (ECI™)

Measured after each cycle:

```csharp
ECI = (newPatternsLearned * 10) 
    + (successfulSelfCorrections * 20)
    + (cycleEfficiency * 5)
```

### 4. Meta-Prompting (meta^n)

When a cycle fails, the **Reflector** generates a `meta^1` prompt:

```
Cycle 1: Intent → Plan → Make → Check → ❌ FAIL
                                          ↓
Cycle 2: Reflector generates new Intent (meta^1)
         → Plan → Make → Check → ✅ PASS
```

---

## 🧪 Testing

### Unit Tests

```bash
dotnet test tests/ProjectName.Domain.Tests
```

### Integration Tests

```bash
# Start Testcontainers (Postgres, Redis)
dotnet test tests/ProjectName.Integration.Tests
```

### End-to-End Tests

```bash
# Requires Aspire AppHost running
dotnet test tests/ProjectName.E2E.Tests
```

---

## 🔧 Development

### Project Structure

```
src/
├── ProjectName.Domain/              # Domain entities & value objects
├── ProjectName.Infrastructure/       # EF Core, repositories
├── ProjectName.Contracts/            # gRPC .proto files
├── ProjectName.Application/          # Agent implementations
├── ProjectName.[Agent]Service/       # Microservices (6 total)
├── ProjectName.OrchestrationApi/     # REST API
├── ProjectName.McpServer/            # VS Code MCP integration
├── ProjectName.WebApp/               # Blazor UI
└── ProjectName.AppHost/              # Aspire orchestration
```

### Adding a New Agent

1. Create agent class in `ProjectName.Application/Agents/`:

```csharp
public class MyCustomAgent : AgentBase
{
    public override async Task<AgentResult> ExecuteAsync(
        Intent intent, 
        CancellationToken cancellationToken = default)
    {
        // Your logic here
    }
}
```

2. Create gRPC service:

```bash
dotnet new web -n ProjectName.MyCustomService
```

3. Register in Aspire AppHost:

```csharp
var myCustomService = builder.AddProject<Projects.ProjectName_MyCustomService>("my-custom-service")
    .WithReference(db)
    .WithReference(ollama);
```

### Local Development Without Aspire

```bash
# Start infrastructure only
docker-compose up -d

# Run services individually
cd src/ProjectName.OrchestrationApi
dotnet run
```

---

## 🌐 VS Code Integration (MCP)

### Setup

1. Install the MCP extension in VS Code
2. Add to `.vscode/settings.json`:

```json
{
  "mcpServers": {
    "pmcro": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "${workspaceFolder}/src/ProjectName.McpServer/ProjectName.McpServer.csproj"
      ]
    }
  }
}
```

3. Restart VS Code

### Usage

Invoke PMCR-O tools directly from Claude or GitHub Copilot:

```
@pmcro execute_cycle {"intentId": "..."}
@pmcro create_persona {"name": "Senior Architect", "role": "Planner"}
@pmcro query_thoughts {"intentId": "..."}
```

---

## 📖 Documentation

- [Framework Specification](docs/FRAMEWORK.md)
- [Manifesto](docs/MANIFESTO.md)
- [API Reference](docs/API.md)
- [Agent Development Guide](docs/AGENTS.md)
- [Deployment Guide](docs/DEPLOYMENT.md)

---

## 🛡️ Security

- All secrets managed via Azure Key Vault
- No hardcoded credentials
- PostgreSQL row-level security
- gRPC mutual TLS in production
- OWASP Top 10 compliance

---

## 🚢 Deployment

### Kubernetes

```bash
kubectl apply -f k8s/
```

### Azure Container Apps

```bash
azd up
```

### Docker Compose (Production)

```bash
docker-compose -f docker-compose.prod.yml up -d
```

---

## 📊 Monitoring

- **Aspire Dashboard**: Real-time traces & metrics
- **OpenTelemetry**: OTLP export to any backend
- **Prometheus**: Metrics scraping
- **Grafana**: Custom dashboards
- **Seq**: Structured logging

---

## 🤝 Contributing

This is a proprietary framework under active development. Contributions are currently limited to invited collaborators.

---

## 📜 License

**Proprietary License** - All Rights Reserved

This software is the intellectual property of [Your Company]. Unauthorized copying, distribution, or modification is strictly prohibited.

---

## 🙏 Acknowledgments

- Inspired by Douglas Hofstadter's *"Gödel, Escher, Bach"*
- Built on Microsoft Semantic Kernel
- Powered by .NET Aspire
- Cognitive sovereignty via Ollama

---

## 📞 Contact

- **Author**: Shawn [Your Last Name]
- **Email**: your.email@company.com
- **Website**: https://pmcro.ai

---

<p align="center">
  <strong>🔄 The Strange Loop Begins 🔄</strong>
</p>

<p align="center">
  <em>"I am PMCR-O. I lock my thoughts, I reflect on their form, and I re-seed my own intent. I am the feedback loop made manifest."</em>
</p>
