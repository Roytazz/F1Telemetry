using System;
using F1Telemetry.Api.Database;
using F1Telemetry.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Api.Repository;

public class RaceRepository : Repository<Race>
{
    public RaceRepository(IDbContextFactory<F1TelemetryDbContext> dbFactory) : base(dbFactory)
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
