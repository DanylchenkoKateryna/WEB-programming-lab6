using System.Net.Http.Json;

namespace ProjectService.HttpClients;

public class EmployeeServiceClient : IEmployeeServiceClient
{
    private readonly HttpClient _http;
    private readonly ILogger<EmployeeServiceClient> _logger;

    public EmployeeServiceClient(HttpClient http, ILogger<EmployeeServiceClient> logger)
    {
        _http   = http;
        _logger = logger;
    }

    public async Task<EmployeeInfo?> GetEmployeeAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<EmployeeInfo>($"api/employees/{id}");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch employee {Id} from EmployeeService", id);
            return null;
        }
    }

    public async Task<bool> EmployeeExistsAsync(int id) =>
        await GetEmployeeAsync(id) != null;
}

public record EmployeeInfo(int Id, string FullName, string Position, string Department);
