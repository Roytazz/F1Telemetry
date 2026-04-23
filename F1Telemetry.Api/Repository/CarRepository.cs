using System;
using F1Telemetry.Api.Database;
using F1Telemetry.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Api.Repository;

public class CarRepository : Repository<Car>
{
    public CarRepository(IDbContextFactory<F1TelemetryDbContext> dbFactory) : base(dbFactory)
    {
    }

    public override async Task<IEnumerable<Car>> GetAll()
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<Car>()
                .Include(c => c.Team)
                .Include(c => c.Driver)
                .ToListAsync();
        });
    }

    public override async Task<Car?> GetById(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<Car>()
                .Include(c => c.Team)
                .Include(c => c.Driver)
                .FirstOrDefaultAsync(c => c.Id == id);
        });
    }
}
