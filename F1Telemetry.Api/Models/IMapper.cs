using System;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Api.Models;

public interface IMapper<TModel, TDTO>
{
    TDTO MapToDTO(TModel model);
    TModel MapFromDTO(TDTO dto);
}
