using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace F1Telemetry.Api.Models;

public class Race : IModelWithId
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    [Required]
    public int TrackId { get; set; }
    public Track? Track { get; set; }
}
