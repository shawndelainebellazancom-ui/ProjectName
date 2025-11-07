Title: Add MCP tool registration + local model config for Ollama-powered agent

This PR registers an MCP tool (agent.run_code_assistant) in the OrchestrationApi project, adds a local MCP manifest (mcp.json),
and provides helper docs and a validation script to wire a local Ollama instance as the model backend. It also adds the
ModelContextProtocol.AspNetCore package reference to enable hosting an MCP server inside the OrchestrationApi.

Changes:
- src/ProjectName.OrchestrationApi/Tools/McpAgentTool.cs (new)
- src/ProjectName.OrchestrationApi/Program.cs (map MCP tool)
- src/ProjectName.OrchestrationApi/ProjectName.OrchestrationApi.csproj (add package)
- mcp.json (manifest)
- tools/validate_local_stack.sh (smoke test)
- docs/ollama-integration.md (guide)
- docs/examples/vscode_mcp_config.ollama.json (example)

Run locally:
1. dotnet restore && dotnet build
2. cd src/ProjectName.OrchestrationApi && dotnet run
3. Start Ollama: ollama serve (or docker-compose up)
4. Run validation: bash tools/validate_local_stack.sh
