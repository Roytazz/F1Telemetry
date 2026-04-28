using System;

namespace F1Telemetry.Shared.DTOs;

public class IdAndDescriptionDTO
{
    public int? Id { get; set; }
    public string Description { get; set; } = string.Empty;
}
