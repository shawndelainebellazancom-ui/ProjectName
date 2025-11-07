param(
    [switch]$PatchFile
)

# Finds a Docker container that exposes container port 5432/tcp and extracts the host port mapping.
# Usage:
#   .\scripts\set-db-port.ps1            -> sets ConnectionStrings__projectname-db in the current process and prints the value
#   .\scripts\set-db-port.ps1 -PatchFile -> additionally patches src/ProjectName.OrchestratorService/appsettings.Development.json

$docker = Get-Command docker -ErrorAction SilentlyContinue
if (-not $docker) {
    Write-Error "Docker CLI not found in PATH. Install Docker Desktop and ensure `docker` is available in your shell."
    exit 2
}

$psOutput = docker ps --format "{{.ID}} {{.Names}} {{.Image}} {{.Ports}}" 2>$null
if (-not $psOutput) {
    Write-Error "No running containers or docker ps returned no output. Ensure AppHost has started containers."
    exit 3
}

# Find a line that contains a host port mapping to container 5432/tcp (e.g. 127.0.0.1:55226->5432/tcp)
$line = $psOutput | Where-Object { $_ -match '->5432/tcp' } | Select-Object -First 1
if (-not $line) {
    Write-Error "No container exposing container port 5432/tcp was found in 'docker ps' output."
    Write-Host "Full 'docker ps' output:"; $psOutput | ForEach-Object { Write-Host $_ }
    exit 4
}

# Container ID is the first token
$containerId = ($line -split ' ')[0]
# Query docker for the port mapping
$portInfo = docker port $containerId 5432/tcp 2>$null
if (-not $portInfo) {
    Write-Error "docker port returned no information for container $containerId"
    exit 5
}

# portInfo sample: "127.0.0.1:55226"
if ($portInfo -match ':(\d+)$') {
    $hostPort = $matches[1]
} else {
    Write-Error "Unable to parse host port from docker port output: $portInfo"
    exit 6
}

$cs = "Host=localhost;Port=$hostPort;Database=pmcrodb;Username=postgres;Password=postgres123!"
Write-Host "Detected Postgres host port: $hostPort"
Write-Host "Setting process environment variable ConnectionStrings__projectname-db to: $cs"
[System.Environment]::SetEnvironmentVariable('ConnectionStrings__projectname-db',$cs,'Process')

if ($PatchFile) {
    # Patch appsettings.Development.json for OrchestratorService
    $relPath = "src\ProjectName.OrchestratorService\appsettings.Development.json"
    $file = Resolve-Path -Path "$PSScriptRoot\..\$relPath" -ErrorAction SilentlyContinue
    if (-not $file) {
        # Fallback: try relative to repository root
        $file = Resolve-Path -Path $relPath -ErrorAction SilentlyContinue
    }
    if (-not $file) {
        Write-Error "Cannot find $relPath to patch. Run this script from the repository root or provide the file manually."
        exit 7
    }
    $filePath = $file.ProviderPath

    if (-not (Test-Path $filePath)) {
        $jsonObj = @{ ConnectionStrings = @{ 'projectname-db' = $cs } }
        $json = $jsonObj | ConvertTo-Json -Depth 5
        Set-Content -Path $filePath -Value $json -Encoding UTF8
        Write-Host "Created new file: $filePath"
    } else {
        $text = Get-Content -Path $filePath -Raw
        try { $obj = $text | ConvertFrom-Json } catch { Write-Error "Failed to parse existing JSON in $filePath"; exit 8 }
        if (-not $obj.ConnectionStrings) { $obj | Add-Member -MemberType NoteProperty -Name ConnectionStrings -Value @{} }
        $obj.ConnectionStrings.'projectname-db' = $cs
        $obj | ConvertTo-Json -Depth 10 | Set-Content -Path $filePath -Encoding UTF8
        Write-Host "Patched $filePath"
    }
}

Write-Host "Done. You can now run the OrchestratorService with the updated connection string (process env set)."
Write-Host "Example: dotnet run --project src/ProjectName.OrchestratorService/ProjectName.OrchestratorService.csproj"
