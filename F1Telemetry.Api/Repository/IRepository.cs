using System;
using F1Telemetry.Api.Models;

namespace F1Telemetry.Api.Repository;

public interface IRepository<TModel>
    where TModel : class, IModelWithId
{
    Task<IEnumerable<TModel>> GetAll();
    Task<TModel?> GetById(int id);
    Task Create(TModel model);
    Task<bool> Update(TModel model);
    Task<bool> Delete(int id);
    Task<bool> Exists(int id);
}
