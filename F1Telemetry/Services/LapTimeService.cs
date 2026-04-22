using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Services;

public class LapTimeService : BaseAPIService<LapTimeDTO>
{
    public LapTimeService(IHttpClientFactory factory) : base(factory, "lapTimes")
    {
    }
}