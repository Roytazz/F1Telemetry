using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace F1Telemetry.Models;

[NotMapped]
public class CarPosition
{
    public Car Car { get; set; }

    public double Position { get; set; }

    public string Icon { get; set; } //Temp
    
    public bool JustWrapped { get; set; } //Temp

    public CarPosition(Car car, double position, string icon, bool justWrapped)
    {
        Car = car;
        Position = position;
        Icon = icon;
        JustWrapped = justWrapped;
    }
}
