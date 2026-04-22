using System;
using System.ComponentModel.DataAnnotations;

namespace F1Telemetry.Api.Models;

public class Track : IModelWithId
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public double Distance { get; set; }

    public double PitStopTime { get; set; }

    public double TireWearIndex { get; set; }

    public double TopSpeedIndex { get; set; }
    
    public double CornerIndex { get; set; }
}
