// src/ProjectName.Prompting/Entities/Constraints.cs
using System.Collections.Generic;

namespace ProjectName.Domain.Entities;
public class Constraint : EntityBase
{
    public required string Name { get; set; }
    public List<string> Boundaries { get; set; } = new();
    public List<string> Requirements { get; set; } = new();
    public Guid? PersonaId { get; set; }
    public Guid? IntentId { get; set; }
}