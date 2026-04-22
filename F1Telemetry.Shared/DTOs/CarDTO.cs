using System;

namespace F1Telemetry.Shared.DTOs;

public class CarDTO
{
    public int Id { get; set; }
    public DriverDTO Driver { get; set; }
    public TeamDTO Team { get; set; }
}
