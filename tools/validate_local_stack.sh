#!/usr/bin/env bash
# tools/validate_local_stack.sh
set -euo pipefail

MCP_URL=${MCP_URL:-http://localhost:8000}
OLLAMA_GEN=${OLLAMA_GEN:-http://127.0.0.1:11434/api/generate}
MCPT_TOOL_NAME="agent.run_code_assistant"

echo "1) Checking MCP server discovery at $MCP_URL..."

# Try two common discovery endpoints (GET and JSON-RPC)
if curl -sSf "$MCP_URL/mcp/tools" -o /tmp/mcp_tools.json; then
  echo "  -> Found MCP /mcp/tools"
  cat /tmp/mcp_tools.json | jq -c '.'
elif curl -sSf -X POST "$MCP_URL" -H "Content-Type: application/json" -d '{"jsonrpc":"2.0","id":1,"method":"tools/list"}' -o /tmp/mcp_tools.json; then
  echo "  -> Found MCP JSON-RPC root (tools/list)"
  cat /tmp/mcp_tools.json | jq -c '.'
else
  echo "FAIL: Could not reach MCP discovery endpoints at $MCP_URL (checked /mcp/tools and JSON-RPC)."
  echo "Suggested next steps: confirm the MCP server is running (dotnet run) and appsettings BindUrl."
  exit 2
fi

echo "2) Attempting to invoke MCP tool (if available): $MCPT_TOOL_NAME"
CALL_PAYLOAD='{"jsonrpc":"2.0","id":2,"method":"tools/call","params":{"name":"'"$MCPT_TOOL_NAME"'","input":{"prompt":"Say hello from validation script"}}}'
if curl -sSf -X POST "$MCP_URL" -H "Content-Type: application/json" -d "$CALL_PAYLOAD" -o /tmp/mcp_call.json; then
  echo "  -> MCP tool call returned:"
  jq -C . /tmp/mcp_call.json || true
else
  echo "WARN: MCP tool invoke failed or not implemented. Check server logs and registration."
fi

echo "3) Testing Ollama /api/generate at $OLLAMA_GEN ..."
GEN_BODY='{"model":"'"${OLLAMA_MODEL:-llama3.2}"'","prompt":"echo hello from validation script","stream":false}'
if curl -sSf -X POST "$OLLAMA_GEN" -H "Content-Type: application/json" -d "$GEN_BODY" -o /tmp/ollama_out.json; then
  RESPONSE=$(jq -r '.response // .choices[0].message.content // empty' /tmp/ollama_out.json || true)
  if [[ -n "$RESPONSE" ]]; then
    echo "PASS: Ollama responded ->"
    echo "$RESPONSE"
  else
    echo "FAIL: Ollama returned an empty response. Dumping raw output:"
    cat /tmp/ollama_out.json
    exit 3
  fi
else
  echo "FAIL: Could not reach Ollama endpoint at $OLLAMA_GEN. Is `ollama serve` running?"
  exit 4
fi

echo "All smoke checks completed (some checks optional)."
