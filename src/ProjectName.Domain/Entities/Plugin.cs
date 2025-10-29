// src/ProjectName.Prompting/Entities/Plugin.cs
using System;
using System.Collections.Generic;

namespace ProjectName.Domain.Entities;
public class Plugin : EntityBase
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string OpenApiUrl { get; set; }
    public required string Version { get; set; }
    public List<string> Tags { get; set; } = new();
    public bool IsManifestation { get; set; }
    public Guid? ManifestationSourceId { get; set; }
    public DateTime RegisteredAt { get; set; }
}