using System;

namespace F1Telemetry.Shared.DTOs;

public class TrackDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Distance { get; set; }
    public double PitStopTime { get; set; }
    public double TireWearIndex { get; set; }
    public double TopSpeedIndex { get; set; }
    public double CornerIndex { get; set; }
}