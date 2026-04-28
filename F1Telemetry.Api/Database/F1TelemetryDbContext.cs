using F1Telemetry.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Api.Database;

public class F1TelemetryDbContext(DbContextOptions<F1TelemetryDbContext> options) : DbContext(options)
{
    public DbSet<Driver> Driver { get; set; } = default!;
    public DbSet<LapTelemetry> LapTelemetry { get; set; } = default!;
    public DbSet<Race> Race { get; set; } = default!;
    public DbSet<Team> Team { get; set; } = default!;
    public DbSet<Track> Track { get; set; } = default!;
}
