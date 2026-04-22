using F1Telemetry.Database;
using F1Telemetry.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Services;

public class LapTimeService : BaseCrudService<LapTime>
{
    public LapTimeService(IDbContextFactory<F1TelemetryContext> dbFactory) : base(dbFactory)
    {
    }
}
