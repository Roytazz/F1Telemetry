using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Services;

public class TrackService : BaseAPIService<TrackDTO>
{
    public TrackService(IHttpClientFactory factory) : base(factory, "tracks")
    {
    }
}