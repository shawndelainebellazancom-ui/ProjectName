# Convenience script to run the MCP test client with Ollama env vars set (PowerShell)
param(
    [string]$OllamaUrl = 'http://127.0.0.1:11434',
    [string]$Model = 'qwen2.5-coder:14b'
)

$env:OLLAMA_URL = $OllamaUrl
$env:OLLAMA_MODEL = $Model

Write-Host "Starting MCP test client with OLLAMA_URL=$OllamaUrl and OLLAMA_MODEL=$Model"
Push-Location (Join-Path $PSScriptRoot '..')
try {
    node test/client.js
}
finally {
    Pop-Location
}
