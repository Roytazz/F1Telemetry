using F1Telemetry.Database;
using F1Telemetry.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Services;

public class TrackService : BaseCrudService<Track>
{
    public TrackService(IDbContextFactory<F1TelemetryContext> dbFactory) : base(dbFactory)
    {
    }
}
