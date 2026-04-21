using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace F1Telemetry.Models;

public class Car
{
    public int Id { get; set; }
    
    [NotMapped]
    public Driver? Driver { get; set; }
    public int DrivedId { get; set; }

    [NotMapped]
    public Team? Team { get; set; }
    public int TeamId { get; set; }

    [NotMapped]
    public IEnumerable<LapTime> LapTimes { get; set; } = Enumerable.Empty<LapTime>();
}
