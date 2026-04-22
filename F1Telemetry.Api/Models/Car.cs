using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace F1Telemetry.Api.Models;

public class Car : IModelWithId
{
    public int Id { get; set; }
    
    [Required]
    public int DriverId { get; set; }
    public Driver? Driver { get; set; }

    [Required]
    public int TeamId { get; set; }
    public Team? Team { get; set; }

    [NotMapped]
    public IEnumerable<LapTime> LapTimes { get; } = Enumerable.Empty<LapTime>();
}
