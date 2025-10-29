// src/ProjectName.Prompting/Entities/Context.cs
using System.Collections.Generic;

namespace ProjectName.Domain.Entities;
public class Context : EntityBase
{
    public Guid? PersonaId { get; set; }
    public Guid? IntentId { get; set; }
    public List<string> Background { get; set; } = new();
    public List<string> Environment { get; set; } = new();
    public List<string> Constraints { get; set; } = new();
}