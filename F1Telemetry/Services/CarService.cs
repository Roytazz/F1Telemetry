using F1Telemetry.Database;
using F1Telemetry.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Services;

public class CarService : BaseCrudService<Car>
{
    public CarService(IDbContextFactory<F1TelemetryContext> dbFactory) : base(dbFactory)
    {
    }

    public override async Task<IEnumerable<Car>> GetAll()
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<Car>()
                .Include(r => r.Driver)
                .Include(r => r.Team)
                .ToListAsync();
        });
    }
}
