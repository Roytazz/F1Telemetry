using F1Telemetry.Database;
using F1Telemetry.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Services;

public class DriverService : BaseCrudService<Driver>
{
    public DriverService(IDbContextFactory<F1TelemetryContext> dbFactory) : base(dbFactory)
    {
    }
}
