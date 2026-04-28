using System;

namespace F1Telemetry.Shared.DTOs;

public class DriverDTO
{    
    public int Id { get; set; }
    public IdAndDescriptionDTO Team { get; set; } = new IdAndDescriptionDTO();
    public string Name { get; set; } = string.Empty;
    public string Abbriviation { get; set; } = string.Empty;
    public int Number { get; set; }
    public double TireWearIndex { get; set; }
    public double CornerIndex { get; set; }
}
