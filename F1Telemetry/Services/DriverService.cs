using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Services;

public class DriverService : BaseAPIService<DriverDTO>
{
    public DriverService(IHttpClientFactory factory) : base(factory, "drivers")
    {
    }
}
