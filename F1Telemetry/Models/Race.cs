using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace F1Telemetry.Models;

public class Race : IModelWithId
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    [Required]
    public int TrackId { get; set; }
    public Track? Track { get; set; }

    [NotMapped]
    public IEnumerable<Car> Cars => CarPositions.Select(x => x.Car);

    [NotMapped]
    public IEnumerable<CarPosition> CarPositions { get; set; } = Enumerable.Empty<CarPosition>(); //Should be on Car?
}
