using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Services;

public class TeamService : BaseAPIService<TeamDTO>
{
    public TeamService(IHttpClientFactory factory) : base(factory, "teams")
    {
    }
}