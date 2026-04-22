using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace F1Telemetry.Models;

public class Driver : IModelWithId
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Abbriviation { get; set; } = string.Empty;

    public int Number { get; set; }

    public double TireWearIndex { get; set; }
    
    public double CornerIndex { get; set; }

    [NotMapped]
    public Team? Team => Car?.Team;

    [NotMapped]
    public Car? Car { get; set; }
}
