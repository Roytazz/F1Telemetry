using System;
using F1Telemetry.Models;

namespace F1Telemetry.Services;

public interface ICarService
{
    public Task<IEnumerable<CarPosition>> GetCarPositions();
}
