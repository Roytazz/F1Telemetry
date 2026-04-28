using System;

namespace F1Telemetry.Shared.DTOs;

public class TeamDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public double PerformanceIndex { get; set; }
    public IEnumerable<IdAndDescriptionDTO> Drivers { get; set; } = Enumerable.Empty<IdAndDescriptionDTO>();
}
