using F1Telemetry.Database;
using F1Telemetry.Models;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Services;

public class BaseCrudService<TModel> : IBaseCrudService<TModel> where TModel : class, IModelWithId
{
    private readonly IDbContextFactory<F1TelemetryContext> _dbFactory;

    public BaseCrudService(IDbContextFactory<F1TelemetryContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    protected async Task ExecuteAsync(Func<F1TelemetryContext, Task> action)
    {
        await using var context = _dbFactory.CreateDbContext();
        await action(context);
    }

    protected async Task<TResult> ExecuteAsync<TResult>(Func<F1TelemetryContext, Task<TResult>> action)
    {
        await using var context = _dbFactory.CreateDbContext();
        return await action(context);
    }

    public async Task Create(TModel model)
    {
        await ExecuteAsync(async (context) =>
        {
            context.Set<TModel>()
                .Add(model);
            await context.SaveChangesAsync();
        });
    }

    public async Task Delete(TModel model)
    {
        await ExecuteAsync(async (context) =>
        {
            context.Set<TModel>()
                .Remove(model);
            await context.SaveChangesAsync();
        });
    }

    public async Task<bool> Exists(int id)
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

    public async Task<bool> Update(TModel model)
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
                return false; //Return failure status instead, like DoesNotExist
            }
        });
    }
}
