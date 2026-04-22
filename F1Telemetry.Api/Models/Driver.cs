using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Api.Models;

public class Driver : IModelWithId, IMapper<Driver, DriverDTO>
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

    public DriverDTO MapToDTO(Driver model) => 
        new DriverDTO(model.Id, model.Name, model.Abbriviation, model.Number, model.TireWearIndex, model.CornerIndex);

    public Driver MapFromDTO(DriverDTO dto) => new Driver
    {
        Id = dto.Id,
        Name = dto.Name,
        Abbriviation = dto.Abbriviation,
        Number = dto.Number,
        TireWearIndex = dto.TireWearIndex,
        CornerIndex = dto.CornerIndex
    };
}
