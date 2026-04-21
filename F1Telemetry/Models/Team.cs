using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace F1Telemetry.Models;

public class Team
{
    public int Id { get; set; }

    public string Color { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public double PerformanceIndex { get; set; }

    public IEnumerable<Car> Cars { get; set; } = Enumerable.Empty<Car>();
    
    [NotMapped]
    public IEnumerable<Driver> Drivers => Cars.Select(c => c.Driver);
}
