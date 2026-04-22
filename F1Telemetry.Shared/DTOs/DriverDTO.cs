using System;

namespace F1Telemetry.Shared.DTOs;

public class DriverDTO
{
    public DriverDTO()
    {
    }
    
    public DriverDTO(int id, string name, string abbriviation, int number, double tireWearIndex, double cornerIndex)
    {
        Id = id;
        Name = name;
        Abbriviation = abbriviation;
        Number = number;
        TireWearIndex = tireWearIndex;
        CornerIndex = cornerIndex;
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public string Abbriviation { get; set; }
    public int Number { get; set; }
    public double TireWearIndex { get; set; }
    public double CornerIndex { get; set; }
}
