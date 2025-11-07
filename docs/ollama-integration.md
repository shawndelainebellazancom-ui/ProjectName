# Integrating a local Ollama instance with VS Code MCP (PMCR-O)

This document explains how to wire your local Ollama runtime into the PMCR-O MCP Server so you can call local models from VS Code (via MCP).

## Summary

- The MCP server accepts two environment variables to control Ollama usage:
  - `OLLAMA_URL` — base URL for the Ollama HTTP API (default: `http://localhost:11434`)
  - `OLLAMA_MODEL` — default model name to use when none is supplied by the caller (example: `qwen2.5-coder:14b`)

- The MCP server will try an HTTP POST to `${OLLAMA_URL}/api/generate`. If that fails, it attempts to run the `ollama` CLI fallback (e.g., `ollama run <model> "<prompt>"`).

## Quick setup (recommended)

1. Ensure Ollama is running locally and listening on the HTTP port (default `11434`). If you installed Ollama differently, note the URL (for example `http://127.0.0.1:11434` or `http://localhost:11434`).

2. Copy the example VS Code MCP configuration and add it to your user or workspace `settings.json`. Use the provided `docs/examples/vscode_mcp_config.ollama.json` as a starting point.

Example snippet (add to `settings.json`):

```json
"mcpServers": {
  "pmcro": {
    "command": "node",
    "args": ["${workspaceFolder}/src/ProjectName.McpServer/dist/index.js"],
    "env": {
      "PMCRO_API_URL": "http://localhost:5100",
      "OLLAMA_URL": "http://127.0.0.1:11434",
      "OLLAMA_MODEL": "qwen2.5-coder:14b",
      "NODE_ENV": "development"
    }
  }
}
```

3. Restart VS Code (or reload window) so the MCP extension picks up the new `mcpServers` entry.

4. Optional: use the included test helper to verify end-to-end connectivity (see below).


## Running the quick smoke test

There is a test client in `src/ProjectName.McpServer/test/client.js` that launches the MCP server and sends a single `ollama_generate` call. You can run it with the recommended environment variables.

PowerShell example:

```powershell
$env:OLLAMA_URL = 'http://127.0.0.1:11434'
$env:OLLAMA_MODEL = 'qwen2.5-coder:14b'
cd src/ProjectName.McpServer
node test/client.js
```

If you prefer, use the provided convenience script `src/ProjectName.McpServer/test/run-client-with-ollama.ps1`.

## Notes and troubleshooting

- If the HTTP API is unreachable, the server will attempt to run the `ollama` CLI. Ensure the `ollama` binary is in your PATH if you want CLI fallback to work.
- If your Ollama HTTP endpoint uses HTTPS or a non-default port, set `OLLAMA_URL` accordingly.
- Default model names differ across installations. Use `ollama list` (CLI) or your Ollama management UI to find available models and update `OLLAMA_MODEL`.

## Security

The MCP Server is intended for local use only. Do not expose `OLLAMA_URL` to untrusted networks.

