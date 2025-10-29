// src/ProjectName.Prompting/Entities/Format.cs
using System.Collections.Generic;

namespace ProjectName.Domain.Entities;
public class Format : EntityBase
{
    public required string Schema { get; set; }
    public List<string> Rules { get; set; } = new();
    public List<string> Observability { get; set; } = new();
    public Guid? IntentId { get; set; }
}