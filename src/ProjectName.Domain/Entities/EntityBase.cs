// src/ProjectName.Prompting/Entities/EntityBase.cs
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectName.Domain.Entities;
public abstract class EntityBase
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public string? DisplayName { get; set; }
    [NotMapped]
    public Dictionary<string, object>? Metadata { get; set; }

}