using F1Telemetry.Api.Database;
using F1Telemetry.Api.Models;
using F1Telemetry.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Api.Controllers;

public class BaseController<TModel, TDTO> : ControllerBase where TModel : class, IModelWithId, IMapper<TModel, TDTO>, new()
{
    private readonly IDbContextFactory<F1TelemetryDbContext> _dbFactory;

    public BaseController(IDbContextFactory<F1TelemetryDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    protected async Task<ActionResult> ExecuteAsync(Func<F1TelemetryDbContext, Task<ActionResult>> action)
    {
        await using var context = _dbFactory.CreateDbContext();
        return await action(context);
    }

    protected async Task<ActionResult<TResult>> ExecuteAsync<TResult>(Func<F1TelemetryDbContext, Task<ActionResult<TResult>>> action)
    {
        await using var context = _dbFactory.CreateDbContext();
        return await action(context);
    }

    [HttpPost]
    public virtual async Task<ActionResult> Create([FromBody] TDTO dto)
    {
        return await ExecuteAsync(async (context) =>
        {
            TModel model = new TModel().MapFromDTO(dto);
            context.Set<TModel>()
                .Add(model);
            await context.SaveChangesAsync();
            return NoContent();
        });
    }

    [HttpDelete("{id:int}")]
    public virtual async Task<ActionResult> Delete(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            TModel? result = await context.Set<TModel>()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (result == null)
            {
                return NotFound();
            }

            context.Set<TModel>()
                .Remove(result);

            await context.SaveChangesAsync();
            return NoContent();
        });
    }

    [HttpGet("exists/{id:int}")]
    public virtual async Task<ActionResult<bool>> Exists(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            bool exists = await context.Set<TModel>()
                .AnyAsync(e => e.Id == id);

            return Ok(exists);
        });
    }

    [HttpGet]
    public virtual async Task<ActionResult<IEnumerable<TDTO>>> GetAll()
    {
        return await ExecuteAsync(async (context) =>
        {
            IEnumerable<TModel> list = await context.Set<TModel>()
                .ToListAsync();

            IEnumerable<TDTO> dtoList = list.Select(m => m.MapToDTO(m));
            return Ok(dtoList);
        });
    }

    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TDTO>> GetById(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            TModel? result = await context.Set<TModel>()
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (result == null) 
            {
                return NotFound();
            }
            return Ok(result.MapToDTO(result));
        });
    }

    [HttpPut]
    public virtual async Task<ActionResult> Update([FromBody] TDTO dto)
    {
        return await ExecuteAsync(async (context) =>
        {
            TModel model = new TModel().MapFromDTO(dto);
            context.Attach(model).State = EntityState.Modified;

            try {
                await context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound();
            }
        });
    }
}