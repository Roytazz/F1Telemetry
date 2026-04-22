using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Api.Models;

public class Race : IModelWithId, IMapper<Race, RaceDTO>
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    [Required]
    public int TrackId { get; set; }
    public Track? Track { get; set; }

    public Race MapFromDTO(RaceDTO dto) => new Race
    {
        Id = dto.Id,
        Date = dto.Date,
        TrackId = dto.Track.Id
    };

    public RaceDTO MapToDTO(Race model) => new RaceDTO
    {
        Id = model.Id,
        Date = model.Date,
        Track = model.Track != null ? new Track().MapToDTO(model.Track) : new TrackDTO()
    };
}
