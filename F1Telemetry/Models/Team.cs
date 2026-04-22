using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace F1Telemetry.Models;

public class Team : IModelWithId
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public double PerformanceIndex { get; set; }

    [NotMapped]
    public IEnumerable<Car> Cars { get; } = Enumerable.Empty<Car>();
}
