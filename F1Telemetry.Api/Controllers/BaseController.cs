using F1Telemetry.Api.Database;
using F1Telemetry.Api.Models;
using F1Telemetry.Api.Repository;
using F1Telemetry.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Api.Controllers;

public class BaseController<TModel, TDTO> : ControllerBase 
     where TModel : class, IModelWithId, IMapper<TModel, TDTO>, new()
{
    private readonly IDbContextFactory<F1TelemetryDbContext> _dbFactory;
    private readonly IRepository<TModel> _repository;

    public BaseController(IDbContextFactory<F1TelemetryDbContext> dbFactory, IRepository<TModel> repository)
    {
        _dbFactory = dbFactory;
        _repository = repository;
    }

    [HttpPost]
    public virtual async Task<ActionResult> Create([FromBody] TDTO dto)
    {
        TModel model = new TModel().MapFromDTO(dto);
        await _repository.Create(model);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public virtual async Task<ActionResult> Delete(int id)
    {
        bool deleted = await _repository.Delete(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("exists/{id:int}")]
    public virtual async Task<ActionResult<bool>> Exists(int id)
    {
        bool exists = await _repository.Exists(id);
        return Ok(exists);
    }

    [HttpGet]
    public virtual async Task<ActionResult<IEnumerable<TDTO>>> GetAll()
    {
        IEnumerable<TModel> list = await _repository.GetAll();
        IEnumerable<TDTO> dtoList = list.Select(m => m.MapToDTO(m));
        return Ok(dtoList);
    }

    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TDTO>> GetById(int id)
    {
        TModel? model = await _repository.GetById(id);
        if(model == null)
        {
            return NotFound();
        }
        return Ok(model.MapToDTO(model));
    }

    [HttpPut]
    public virtual async Task<ActionResult> Update([FromBody] TDTO dto)
    {
        TModel model = new TModel().MapFromDTO(dto);
        bool updated = await _repository.Update(model);
        return updated ? NoContent() : NotFound();
    }
}