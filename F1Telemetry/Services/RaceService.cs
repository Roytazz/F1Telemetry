using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Services;

public class RaceService : BaseAPIService<RaceDTO>
{
    public RaceService(IHttpClientFactory factory) : base(factory, "races")
    {
    }
}