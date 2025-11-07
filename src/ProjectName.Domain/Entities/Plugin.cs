using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ProjectName.Domain.Entities;

// ========================================================================
// PLUGIN - Extends system with external capabilities
// Enables MCP tools, RAG utilities, etc.
// ========================================================================
public class Plugin : EntityBase
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string OpenApiUrl { get; set; }
    public required string Version { get; set; }
    public bool IsManifestation { get; set; } = false;
    public Guid? ManifestationSourceId { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public bool IsEnabled { get; set; } = true;

    public string TagsJson { get; set; } = "[]";
    public string CapabilitiesJson { get; set; } = "[]";

    [NotMapped]
    public List<string> Tags
    {
        get => JsonSerializer.Deserialize<List<string>>(TagsJson) ?? new();
        set => TagsJson = JsonSerializer.Serialize(value);
    }

    [NotMapped]
    public List<string> Capabilities
    {
        get => JsonSerializer.Deserialize<List<string>>(CapabilitiesJson) ?? new();
        set => CapabilitiesJson = JsonSerializer.Serialize(value);
    }

    // Navigation
    public Plugin? ManifestationSource { get; set; }
    public ICollection<Plugin> Manifestations { get; set; } = new List<Plugin>();

    // Domain methods
    public void Enable() => IsEnabled = true;
    public void Disable() => IsEnabled = false;
    public bool HasCapability(string capability) => Capabilities.Contains(capability);
}
