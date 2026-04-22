using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Services;

public class DriverService
{
    private readonly HttpClient _http;
    public DriverService(HttpClient http)
    {
        _http = http;
    }

    public async Task<IEnumerable<DriverDTO>> GetAll()
    {
        IEnumerable<DriverDTO>? result = await _http.GetFromJsonAsync<IEnumerable<DriverDTO>>("api/drivers");
        return result ?? new List<DriverDTO>();
    }

    public async Task<DriverDTO?> GetById(int id)
    {
        return await _http.GetFromJsonAsync<DriverDTO>($"api/drivers/{id}");
    }

    public async Task Create(DriverDTO driver)
    {
        await _http.PostAsJsonAsync("api/drivers", driver);
    }

    public async Task Update(DriverDTO driver)
    {
        await _http.PutAsJsonAsync($"api/drivers", driver);
    }

    public async Task Delete(int id)
    {
        await _http.DeleteAsync($"api/drivers/{id}");
    }

    public async Task<bool> Exists(int id)
    {
        return await _http.GetFromJsonAsync<bool>($"api/drivers/{id}");
    }
}
