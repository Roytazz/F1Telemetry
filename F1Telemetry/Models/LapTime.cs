using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace F1Telemetry.Models;

public class LapTime
{
    public int Id { get; set; }

    [NotMapped]
    public Driver? Driver { get; set; }
    public int DriverId { get; set; }

    public double Sector1Time { get; set; }
    public double Sector2Time { get; set; }
    public double Sector3Time { get; set; }
    
    [NotMapped]
    public double TotalTime => Sector1Time + Sector2Time + Sector3Time;
}
