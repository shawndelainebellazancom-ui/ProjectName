// src/ProjectName.Prompting/Entities/Intent.cs
using System.Collections.Generic;

namespace ProjectName.Domain.Entities;
public class Intent : EntityBase
{
    public required string Goal { get; set; }
    public string? Description { get; set; }
    public required string Scope { get; set; }
    public required string Level { get; set; } // Base, Meta, MetaMeta, MetaMetaMeta
    public Guid? ParentIntentId { get; set; }
    public List<string> Tags { get; set; } = new();
}