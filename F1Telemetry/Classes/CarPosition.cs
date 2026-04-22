using System;
using System.ComponentModel.DataAnnotations.Schema;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Classes;

[NotMapped]
public class CarPosition
{
    public CarDTO Car { get; set; }

    public double Position { get; set; }

    public string Icon { get; set; } //Temp
    
    public bool JustWrapped { get; set; } //Temp

    public CarPosition(int id, string name, double position, string color, string icon)
    {
        Car = new CarDTO {
            Id = id, 
            Driver = new DriverDTO { Name = id.ToString(), Abbriviation = id.ToString() },
            Team = new TeamDTO { Color = color }
        };
        Position = position;
        Icon = icon;
    }
}
