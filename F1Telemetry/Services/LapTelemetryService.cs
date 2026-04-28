using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Services;

public class LapTelemetryService : BaseAPIService<LapTelemetryDTO>
{
    public LapTelemetryService(IHttpClientFactory factory) : base(factory, "laptelemetry")
    {
    }
}