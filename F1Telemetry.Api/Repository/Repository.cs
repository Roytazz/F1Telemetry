using System;
using F1Telemetry.Api.Database;
using F1Telemetry.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Api.Repository;

public class Repository<TModel> : IRepository<TModel>
    where TModel : class, IModelWithId, new()
{
    private readonly IDbContextFactory<F1TelemetryDbContext> _dbFactory;

    public Repository(IDbContextFactory<F1TelemetryDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }
    
    protected async Task ExecuteAsync(Func<F1TelemetryDbContext, Task> action)
    {
        await using var context = _dbFactory.CreateDbContext();
        await action(context);
    }

    protected async Task<TResult> ExecuteAsync<TResult>(Func<F1TelemetryDbContext, Task<TResult>> action)
    {
        await using var context = _dbFactory.CreateDbContext();
        return await action(context);
    }

    public virtual async Task Create(TModel model)
    {
        await ExecuteAsync(async (context) =>
        {
            context.Set<TModel>().Add(model);
            await context.SaveChangesAsync();
        });
    }

    public virtual async Task<bool> Delete(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            TModel? result = await context.Set<TModel>()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (result == null)
            {
                return false;
            }

            context.Set<TModel>()
                .Remove(result);

            await context.SaveChangesAsync();
            return true;
        });
    }

    public virtual async Task<bool> Exists(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<TModel>()
                .AnyAsync(e => e.Id == id);
        });
    }

    public virtual async Task<IEnumerable<TModel>> GetAll()
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<TModel>()
                .ToListAsync();
        });
    }

    public virtual async Task<TModel?> GetById(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            return await context.Set<TModel>()
                .FirstOrDefaultAsync(m => m.Id == id);
        });
    }

    public virtual async Task<bool> Update(TModel model)
    {
        return await ExecuteAsync(async (context) =>
        {
            context.Attach(model).State = EntityState.Modified;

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
}
