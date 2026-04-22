using F1Telemetry.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Database;

public class F1TelemetryContext(DbContextOptions<F1TelemetryContext> options) : DbContext(options)
{
    public DbSet<Car> Car { get; set; } = default!;
    //public DbSet<Driver> Driver { get; set; } = default!;
    public DbSet<LapTime> LapTime { get; set; } = default!;
    public DbSet<Race> Race { get; set; } = default!;
    public DbSet<Team> Team { get; set; } = default!;
    public DbSet<Track> Track { get; set; } = default!;
}
