using System;
using System.ComponentModel.DataAnnotations.Schema;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Classes;

[NotMapped]
public class CarPosition
{
    public DriverDTO Driver { get; set; }

    public double Position { get; set; }

    public string Icon { get; set; } //Temp
    
    public bool JustWrapped { get; set; } //Temp

    public string Color { get; set; }

    public CarPosition(int id, string name, double position, string color, string icon)
    {
        Driver = new DriverDTO {
            Id = id, 
            Abbriviation = id.ToString()
            /*Team = new TeamDTO { Color = color }*/
        };
        Position = position;
        Icon = icon;
        Color = color;
    }
}
