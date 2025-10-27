# ProjectName

## Self-Referential CRUD Architecture for Cognitive Prompts

A .NET Aspire 9.5.2 + Telerik Blazor 11.3.0 application that manages AI prompts as first-class entities.

### Architecture
- **PMCR-O Cognitive Loop**: Planner → Maker → Checker → Reflector → Optimizer
- **Clean Architecture**: 7-layer design with Generic Repository + Unit of Work
- **Tech Stack**: PostgreSQL, Redis, Ollama, Telerik UI for Blazor

### Project Structure
ProjectName/
├── src/                    # Source code
├── test/                   # Unit & Integration tests
├── docs/                   # Documentation
└── design-assets/          # Telerik themes & design files

### Quick Start
1. Install .NET 8+ SDK
2. Install Aspire workload: `dotnet workload install aspire`
3. Clone and navigate: `cd ProjectName`
4. Run: `dotnet run --project src/ProjectName.AppHost`
5. Open dashboard: https://localhost:17099

### License
MIT License - See LICENSE file
EOF

# Add and commit
git add .
git commit -m "chore: initialize repository with README and .gitignore"

# Create development branch
git checkout -b development
git push -u origin development

# Create feature branch for initial setup
git checkout -b feature/initial-setup