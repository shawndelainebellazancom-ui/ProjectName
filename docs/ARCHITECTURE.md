# PMCR-O Architecture

## Cognitive Domain Model
The system models PMCR-O directives as database entities:

- **Prompt**: Root aggregate containing persona, intent, context, format, constraints, thought
- **Persona**: { role, expertise, voice }
- **Intent**: { clear goal statement }
- **Context**: { relevant background and constraints }
- **Format**: { output structure and rules }
- **Constraint**: { boundaries and requirements }
- **Thought**: { step-by-step reasoning process }

## Technology Stack
- **.NET Aspire 9.5.2**: Cloud-native orchestration
- **Telerik UI for Blazor 11.3.0**: Rich UI components
- **PostgreSQL**: Relational storage
- **Redis**: Caching layer
- **Ollama**: Local LLM integration
- **Clean Architecture**: Domain-driven design

## Design Patterns
- Generic Repository Pattern
- Unit of Work Pattern
- CQRS with MediatR
- Manual mapping with C# Records
- FluentValidation