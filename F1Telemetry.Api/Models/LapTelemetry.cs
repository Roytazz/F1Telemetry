using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Api.Models;

public class LapTelemetry : IModelWithId, IMapper<LapTelemetry, LapTelemetryDTO>
{
    public int Id { get; set; }

    [Required]
    public int DriverId { get; set; }
    public Driver? Driver { get; set; }

    [Required]
    public int RaceId { get; set; }
    public Race? Race { get; set; }

    public int Lap { get; set; }
    public bool Pitstop { get; set; }
    public double Sector1Time { get; set; }
    public double Sector2Time { get; set; }
    public double Sector3Time { get; set; }
    
    [NotMapped]
    public double LapTime => Sector1Time + Sector2Time + Sector3Time;

    public LapTelemetry MapFromDTO(LapTelemetryDTO dto) => new LapTelemetry
    {
        Id = dto.Id,
        DriverId = (int)dto.Driver.Id!,
        RaceId = (int)dto.Race.Id!,
        Lap = dto.Lap,
        Pitstop = dto.Pitstop,
        Sector1Time = dto.Sector1Time,
        Sector2Time = dto.Sector2Time,
        Sector3Time = dto.Sector3Time
    };

    public LapTelemetryDTO MapToDTO(LapTelemetry model) => new LapTelemetryDTO
    {
        Id = model.Id,
        Driver = new IdAndDescriptionDTO { Id = model.DriverId, Description = model.Driver != null ? model.Driver!.Name : string.Empty },
        Race = new IdAndDescriptionDTO { Id = model.RaceId, Description = model.Race != null && model.Race.Track != null ? model.Race.Track.Name : string.Empty },
        Lap = model.Lap,
        Pitstop = model.Pitstop,
        Sector1Time = model.Sector1Time,
        Sector2Time = model.Sector2Time,
        Sector3Time = model.Sector3Time
    };
}
