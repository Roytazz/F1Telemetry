using System.Net.Http.Json;
using F1Telemetry.Models;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Services;

public class ExampleApiService
{
    private readonly HttpClient _http;
    public ExampleApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<DriverDTO>> GetDriversAsync()
    {
        var res = await _http.GetFromJsonAsync<List<DriverDTO>>("api/drivers");
        return res ?? new List<DriverDTO>();
    }
}
