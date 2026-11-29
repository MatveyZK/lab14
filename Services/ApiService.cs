using System.Net.Http.Json;
using lab14.Models;

namespace lab14.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService()
    {
        _httpClient = new HttpClient();
        // ВАЖНО: Для эмулятора Android используйте 10.0.2.2!
        // Для Windows (WinUI) - localhost. Порт берите из консоли запуска ЛР12.
        _httpClient.BaseAddress = new Uri("http://10.0.2.2:5271/api/");
    }

    public async Task<List<EmergencyCall>> GetCallsAsync()
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<List<EmergencyCall>>("calls") ?? new List<EmergencyCall>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка GET: {ex.Message}");
            throw; // Пробрасываем ошибку, чтобы UI её показал
        }
    }

    public async Task<EmergencyCall> AddCallAsync(EmergencyCall call)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("calls", call);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<EmergencyCall>();
            }
            throw new Exception($"Сервер вернул код {response.StatusCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка POST: {ex.Message}");
            throw; 
        }
    }
}