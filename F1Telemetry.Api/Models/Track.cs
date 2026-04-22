using System;
using System.ComponentModel.DataAnnotations;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Api.Models;

public class Track : IModelWithId, IMapper<Track, TrackDTO>
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public double Distance { get; set; }

    public double PitStopTime { get; set; }

    public double TireWearIndex { get; set; }

    public double TopSpeedIndex { get; set; }
    
    public double CornerIndex { get; set; }

    public Track MapFromDTO(TrackDTO dto) => new Track
    {
        Id = dto.Id,
        Name = dto.Name,
        Distance = dto.Distance,
        PitStopTime = dto.PitStopTime,
        TireWearIndex = dto.TireWearIndex,
        TopSpeedIndex = dto.TopSpeedIndex,
        CornerIndex = dto.CornerIndex
    };

    public TrackDTO MapToDTO(Track model) => new TrackDTO
    {
        Id = model.Id,
        Name = model.Name,
        Distance = model.Distance,
        PitStopTime = model.PitStopTime,
        TireWearIndex = model.TireWearIndex,
        TopSpeedIndex = model.TopSpeedIndex,
        CornerIndex = model.CornerIndex
    };
}
