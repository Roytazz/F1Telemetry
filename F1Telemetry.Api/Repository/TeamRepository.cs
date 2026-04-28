using System;
using F1Telemetry.Api.Database;
using F1Telemetry.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Api.Repository;

public class TeamRepository : Repository<Team>
{
    public TeamRepository(IDbContextFactory<F1TelemetryDbContext> dbFactory) : base(dbFactory)
    {
    }

    public override async Task<IEnumerable<Team>> GetAll()
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<Team>()
                .Include(r => r.Drivers)
                .ToListAsync();
        });
    }

    public override async Task<Team?> GetById(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<Team>()
                .Include(r => r.Drivers)
                .FirstOrDefaultAsync(r => r.Id == id);
        });
    }

    public override async Task<bool> Update(Team model)
    {
        return await ExecuteAsync(async (context) =>
        {
            Team? existingTeam = await context.Team
                .Include(t => t.Drivers)
                .FirstOrDefaultAsync(t => t.Id == model.Id);
            
            if(existingTeam == null)
            {
                return false;
            }

            foreach (Driver driver in existingTeam.Drivers)
            {
                driver.TeamId = null;
            }

            IEnumerable<Driver> selectedDrivers = await context.Driver
                .Where(d => model.Drivers.Contains(d))
                .ToListAsync();

            foreach (Driver driver in selectedDrivers)
            {
                driver.TeamId = existingTeam.Id;
            }

            //context.Attach(model).State = EntityState.Modified;

            try {
                await context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        });
    }

    public override async Task<bool> Delete(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            Team? result = await context.Set<Team>()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (result == null)
            {
                return false;
            }

            IEnumerable<Driver> drivers = await context.Driver
                .Where(d => d.TeamId == id)
                .ToListAsync();

            foreach (Driver driver in drivers)
            {
                driver.TeamId = null;
            }

            context.Set<Team>()
                .Remove(result);

            await context.SaveChangesAsync();
            return true;
        });
    }
}