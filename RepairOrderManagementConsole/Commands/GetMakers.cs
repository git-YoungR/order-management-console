using System.Text.Json;
using RepairOrderManagementConsole.Commands.Common;
using RepairOrderManagementConsole.Common;

namespace RepairOrderManagementConsole.Commands;

public class GetMakers : ICommand
{
    private readonly HttpClient _httpClient;
    private readonly string _url;

    public GetMakers(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _url = "api/makers";
    }

    public string Name => "GetMakers";
    public string Description => "Get all makers from the API";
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
            var makers = JsonSerializer.Deserialize<List<string>>(result);

            if (makers != null)
            {
                foreach (var maker in makers)
                {
                    Console.WriteLine(maker);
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