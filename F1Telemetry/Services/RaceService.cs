using F1Telemetry.Database;
using F1Telemetry.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Services;

public class RaceService : BaseCrudService<Race>
{
    public RaceService(IDbContextFactory<F1TelemetryContext> dbFactory) : base(dbFactory)
    {
    }

    public override async Task<IEnumerable<Race>> GetAll()
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<Race>()
                .Include(r => r.Track)
                .ToListAsync();
        });
    }

    public override async Task<Race?> GetById(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<Race>()
                .Include(r => r.Track)
                .FirstOrDefaultAsync(r => r.Id == id);
        });
    }
}
