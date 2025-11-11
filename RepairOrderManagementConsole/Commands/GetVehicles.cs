using System.Text.Json;
using RepairOrderManagementConsole.Commands.Common;
using RepairOrderManagementConsole.Common;

namespace RepairOrderManagementConsole.Commands;

public class GetVehicles : ICommand
{
    private readonly HttpClient _httpClient;
    private readonly string _url;

    public GetVehicles(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _url = "api/vehicles";
    }

    public string Name => "GetVehicles";
    public string Description => "Get all vehicles from the API";

    public async Task ExecuteAsync(string[] args)
    {
        try
        {
            var response = await _httpClient.GetAsync(_url);
            if (!response.IsSuccessStatusCode)
            {
                await response.PrintAbpErrorAsync();
                return;
            }

            var result = await response.Content.ReadAsStringAsync();
            var vehicles = JsonSerializer.Deserialize<List<string>>(result);

            if (vehicles != null)
            {
                foreach (var vehicle in vehicles)
                {
                    Console.WriteLine(vehicle);
                }
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Request error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}