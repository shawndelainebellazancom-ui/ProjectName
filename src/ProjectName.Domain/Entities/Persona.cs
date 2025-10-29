// src/ProjectName.Prompting/Entities/Persona.cs
using System.Collections.Generic;

namespace ProjectName.Domain.Entities;
public class Persona : EntityBase
{
    public required string Role { get; set; }
    public required string Name { get; set; }
    public List<string> Expertise { get; set; } = new();
    public required string Voice { get; set; }
    public List<string> StageAffinity { get; set; } = new(); // Plan, Make, Check, Reflect, Optimize, Orchestrate
    public required string MetaLevel { get; set; } // Base, Meta, MetaMeta, MetaMetaMeta
    public List<string> Constraints { get; set; } = new();
}