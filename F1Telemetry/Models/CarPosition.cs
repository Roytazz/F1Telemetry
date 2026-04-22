using System;
using System.ComponentModel.DataAnnotations.Schema;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Models;

[NotMapped]
public class CarPosition
{
    public Car Car { get; set; }

    public double Position { get; set; }

    public string Icon { get; set; } //Temp
    
    public bool JustWrapped { get; set; } //Temp

    public CarPosition(int id, string name, double position, string color, string icon)
    {
        Car = new Car {
            Id = id, 
            Driver = new DriverDTO { Name = id.ToString(), Abbriviation = id.ToString() },
            Team = new Team { Color = color }
        };
        Position = position;
        Icon = icon;
    }
}
