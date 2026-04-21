using System;
using F1Telemetry.Models;

namespace F1Telemetry.Services;

public class CarService : ICarService
{
    public Task<IEnumerable<CarPosition>> GetCarPositions()
    {
        throw new NotImplementedException();
    }
}
