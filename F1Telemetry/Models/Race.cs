using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace F1Telemetry.Models;

public class Race
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    [NotMapped]
    public Track? Track { get; set; }
    public int TrackId { get; set; }

    [NotMapped]
    public IEnumerable<CarPosition> CarPositions { get; set; } = Enumerable.Empty<CarPosition>();

    [NotMapped]
    public IEnumerable<Car> Cars => CarPositions.Select(cp => cp.Car);
}
