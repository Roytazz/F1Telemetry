using System;

namespace F1Telemetry.Api.Models;

public interface IMapper<TModel, TDTO>
{
    TDTO MapToDTO(TModel model);
    TModel MapFromDTO(TDTO dto);
}
