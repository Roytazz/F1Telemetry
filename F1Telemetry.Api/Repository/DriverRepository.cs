using System;
using F1Telemetry.Api.Database;
using F1Telemetry.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Api.Repository;

public class DriverRepository : Repository<Driver>
{
    public DriverRepository(IDbContextFactory<F1TelemetryDbContext> dbFactory) : base(dbFactory)
    {
    }

    public override async Task<IEnumerable<Driver>> GetAll()
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<Driver>()
                .Include(r => r.Team)
                .ToListAsync();
        });
    }

    public override async Task<Driver?> GetById(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<Driver>()
                .Include(r => r.Team)
                .FirstOrDefaultAsync(r => r.Id == id);
        });
    }
    
    public async Task<IEnumerable<Driver>> GetAvailable()
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<Driver>()
                .Where(r => r.TeamId == null)
                .ToListAsync();
        });
    }
}