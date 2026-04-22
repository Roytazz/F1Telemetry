using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Services;

public class CarService : BaseAPIService<CarDTO>
{
    public CarService(IHttpClientFactory factory) : base(factory, "cars")
    {
    }
}