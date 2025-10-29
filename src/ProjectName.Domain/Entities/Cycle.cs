// src/ProjectName.Prompting/Entities/Cycle.cs
using System;

namespace ProjectName.Domain.Entities;
public class Cycle : EntityBase
{
    public required string Stage { get; set; } // Plan, Make, Check, Reflect, Optimize, Orchestrate
    public Guid IntentId { get; set; }
    public required string Status { get; set; } // Started, Completed, Failed, Locked
    public DateTime Timestamp { get; set; }
}