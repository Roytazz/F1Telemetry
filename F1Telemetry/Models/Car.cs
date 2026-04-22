using System.ComponentModel.DataAnnotations;

namespace F1Telemetry.Models;

public class Car : IModelWithId
{
    public int Id { get; set; }
    
    [Required]
    public int DriverId { get; set; }
    public Driver? Driver { get; set; }

    [Required]
    public int TeamId { get; set; }
    public Team? Team { get; set; }

    public IEnumerable<LapTime> LapTimes { get; } = Enumerable.Empty<LapTime>();
}
