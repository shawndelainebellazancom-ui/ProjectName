# set-db-port helper

This repository includes a small PowerShell helper `scripts/set-db-port.ps1` to simplify local development when Aspire (AppHost) maps Postgres to a dynamic host port.

What it does

- Finds a running Docker container that exposes container port `5432/tcp` (Postgres).
- Extracts the host port mapped to that container port (e.g. `127.0.0.1:55226` -> `55226`).
- Sets the process environment variable `ConnectionStrings__projectname-db` so that a `dotnet run` launched from the same shell uses the correct connection string.
- If invoked with `-PatchFile`, it will also update `src/ProjectName.OrchestratorService/appsettings.Development.json` to contain the detected connection string.

Usage

- Set env var for current shell and run the service:

```powershell
.\scripts\set-db-port.ps1
dotnet run --project src/ProjectName.OrchestratorService/ProjectName.OrchestratorService.csproj
```

- Patch the OrchestratorService development config (persistent):

```powershell
.\scripts\set-db-port.ps1 -PatchFile
```

Notes

- The script assumes Docker Desktop is running and that AppHost has started the Postgres container.
- If you run multiple Postgres containers, the script picks the first one that exposes `5432/tcp`. We can make the selection smarter (match container name) if you prefer.
- For long-running development workflows I recommend starting `ProjectName.AppHost` (it orchestrates Postgres, Redis, Ollama and the microservices) and using the Aspire dashboard it prints on startup to inspect container status.

Fixed-host-port alternative

If you prefer a stable host port (e.g., always `5432`), you can modify `src/ProjectName.AppHost/Program.cs` to request a published host port for the Postgres container. Some Aspire versions expose an API for this (e.g. `.WithHostPort(5432)` or `.WithPortMapping(hostPort: 5432, containerPort: 5432)`). If you'd like, I can attempt to apply that change to `Program.cs` — tell me which host port to reserve.
