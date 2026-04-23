using System;
using System.ComponentModel.DataAnnotations;

namespace F1Telemetry.Shared.DTOs;

public class CarDTO
{
    public int Id { get; set; }
    public DriverDTO Driver { get; set; } = new DriverDTO();
    public TeamDTO Team { get; set; } = new TeamDTO();
}
