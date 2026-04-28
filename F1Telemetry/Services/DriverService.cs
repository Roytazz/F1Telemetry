using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Services;

public class DriverService : BaseAPIService<DriverDTO>
{
    public DriverService(IHttpClientFactory factory) : base(factory, "drivers")
    {
    }

    public virtual async Task<IEnumerable<DriverDTO>> GetAvailable()
    {
        IEnumerable<DriverDTO>? result = await _http.GetFromJsonAsync<IEnumerable<DriverDTO>>($"api/{apiEndpoint}/available");
        return result ?? new List<DriverDTO>();
    }
}
