using System;

namespace F1Telemetry.Shared.DTOs;

public class LapTimeDTO
{
    public int Id { get; set; }
    public DriverDTO Driver { get; set; } = new DriverDTO();
    public double Sector1Time { get; set; }
    public double Sector2Time { get; set; }
    public double Sector3Time { get; set; }
}
