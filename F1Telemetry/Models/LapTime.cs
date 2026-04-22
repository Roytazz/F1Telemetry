using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Models;

public class LapTime : IModelWithId
{
    public int Id { get; set; }

    [Required]
    public int DriverId { get; set; }
    public DriverDTO? Driver { get; set; }

    public double Sector1Time { get; set; }
    public double Sector2Time { get; set; }
    public double Sector3Time { get; set; }
    
    [NotMapped]
    public double TotalTime => Sector1Time + Sector2Time + Sector3Time;
}
