# PMCR-O MCP Server

## Overview

The **PMCR-O MCP Server** implements the [Model Context Protocol](https://modelcontextprotocol.io/) to enable VS Code integration with the PMCR-O cognitive architecture.

This server **runs locally** (not as a container) and communicates with the OrchestrationApi via HTTP.

---

## Architecture

```
┌─────────────────────────────────────────┐
│          VS CODE                         │
│  ┌───────────────────────────────────┐  │
│  │  Claude / GitHub Copilot          │  │
│  │  (MCP Client)                     │  │
│  └───────────────────────────────────┘  │
│                ↓ stdio                   │
│  ┌───────────────────────────────────┐  │
│  │  PMCR-O MCP Server                │  │
│  │  (This Project)                   │  │
│  └───────────────────────────────────┘  │
└─────────────────────────────────────────┘
                 ↓ HTTP
┌─────────────────────────────────────────┐
│  OrchestrationApi                        │
│    - http://localhost:5100               │
│    - CRUD for domain entities            │
│    - Execute PMCR-O cycles               │
└─────────────────────────────────────────┘
```

---

## Setup Instructions

### 1. Build the MCP Server

```bash
cd src/ProjectName.McpServer
dotnet build
```

### 2. Configure VS Code

Add the following to your VS Code `settings.json`:

```json
{
  "mcpServers": {
    "pmcro": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "/path/to/ProjectName.McpServer/ProjectName.McpServer.csproj"
      ],
      "env": {
        "ORCHESTRATION_API_URL": "http://localhost:5100"
      }
    }
  }
}
```

### 3. Start the Aspire AppHost

```bash
cd src/ProjectName.AppHost
dotnet run
```

This will start:
- PostgreSQL (port 5432)
- Redis (port 6379)
- Ollama (port 11434)
- OrchestrationApi (port 5100)
- All PMCR-O agent services

### 4. Use MCP Tools in VS Code

Once configured, you can invoke PMCR-O tools from Claude or GitHub Copilot:

```
@pmcro compile_prompt {"promptId": "123e4567-e89b-12d3-a456-426614174000"}
@pmcro execute_cycle {"intentId": "..."}
@pmcro create_persona {"name": "Senior Architect", "role": "Planner"}
```

---

## Available Tools

### `compile_prompt`
Compiles a `.mdc` prompt into executable format.

**Parameters:**
- `promptId` (string, required): GUID of the prompt

**Example:**
```json
{
  "promptId": "123e4567-e89b-12d3-a456-426614174000"
}
```

### `execute_cycle`
Executes a full PMCR-O cycle.

**Parameters:**
- `intentId` (string, required): GUID of the intent
- `startStage` (string, optional): Starting stage (default: "Plan")

**Example:**
```json
{
  "intentId": "987f6543-e21c-43d2-b567-312345678901",
  "startStage": "Plan"
}
```

### `create_persona`
Creates a new agent persona.

**Parameters:**
- `name` (string, required): Persona name
- `role` (string, required): Agent role
- `expertise` (array, optional): Areas of expertise

**Example:**
```json
{
  "name": "Senior Architect",
  "role": "Planner",
  "expertise": ["microservices", "DDD", "event-driven"]
}
```

### `query_thoughts`
Queries the thought database.

**Parameters:**
- `personaId` (string, optional): Filter by persona
- `intentId` (string, optional): Filter by intent
- `model` (string, optional): Thought model type

**Example:**
```json
{
  "personaId": "...",
  "model": "TreeOfThought"
}
```

---

## Troubleshooting

### MCP Server not connecting

1. Verify OrchestrationApi is running:
   ```bash
   curl http://localhost:5100/api/health
   ```

2. Check MCP Server logs:
   ```bash
   dotnet run --project src/ProjectName.McpServer/ProjectName.McpServer.csproj
   ```

3. Ensure VS Code MCP extension is installed and enabled.

### Tools not appearing in VS Code

1. Restart VS Code after updating `settings.json`
2. Check VS Code Developer Tools (Help → Toggle Developer Tools) for errors
3. Verify the `mcpServers` configuration is correct

---

## Security Notes

- The MCP Server runs with the same permissions as your user account
- It communicates with OrchestrationApi over HTTP (use HTTPS in production)
- Never expose the MCP Server to the network—it's designed for local use only

---

## Next Steps

1. Create a Persona: `@pmcro create_persona {"name": "My Agent", "role": "Maker"}`
2. Create an Intent in the UI or via API
3. Execute a cycle: `@pmcro execute_cycle {"intentId": "..."}`
4. Query results: `@pmcro query_thoughts {"intentId": "..."}`
