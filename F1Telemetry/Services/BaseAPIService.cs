using System;

namespace F1Telemetry.Services;

public class BaseAPIService<TDTO>
{
    protected readonly HttpClient _http;
    protected readonly string apiEndpoint;
    
    public BaseAPIService(IHttpClientFactory factory, string apiEndpoint)
    {
        _http = factory.CreateClient("Api");
        this.apiEndpoint = apiEndpoint;
    }

    public virtual async Task<IEnumerable<TDTO>> GetAll()
    {
        IEnumerable<TDTO>? result = await _http.GetFromJsonAsync<IEnumerable<TDTO>>($"api/{apiEndpoint}");
        return result ?? new List<TDTO>();
    }

    public virtual async Task<TDTO?> GetById(int id)
    {
        return await _http.GetFromJsonAsync<TDTO>($"api/{apiEndpoint}/{id}");
    }

    public virtual async Task Create(TDTO dto)
    {
        await _http.PostAsJsonAsync($"api/{apiEndpoint}", dto);
    }

    public virtual async Task Update(TDTO dto)
    {
        await _http.PutAsJsonAsync($"api/{apiEndpoint}", dto);
    }

    public virtual async Task Delete(int id)
    {
        await _http.DeleteAsync($"api/{apiEndpoint}/{id}");
    }

    public virtual async Task<bool> Exists(int id)
    {
        return await _http.GetFromJsonAsync<bool>($"api/{apiEndpoint}/{id}");
    }
}
