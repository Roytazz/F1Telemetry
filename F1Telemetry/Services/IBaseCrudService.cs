using System;
using F1Telemetry.Models;

namespace F1Telemetry.Services;

public interface IBaseCrudService<TModel> where TModel : class
{
    public Task<IEnumerable<TModel>> GetAll();
    public Task<TModel?> GetById(int id);
    public Task Create(TModel model);
    public Task<bool> Update(TModel model);
    public Task Delete(TModel model);
    public Task<bool> Exists(int id);
}
