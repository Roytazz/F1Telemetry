using System;

namespace F1Telemetry.Shared.DTOs;

public class RaceDTO
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public TrackDTO Track { get; set; } = new TrackDTO();
}