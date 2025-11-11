using System.Text.Json;
using RepairOrderManagementConsole.Commands.Common;
using RepairOrderManagementConsole.Common;

namespace RepairOrderManagementConsole.Commands;

public class GetModels : ICommand
{
    private readonly HttpClient _httpClient;
    private readonly string _url;

    public GetModels(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _url = "api/models";
    }

    public string Name => "GetModels";
    public string Description => "Get all models from the API";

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
            var models = JsonSerializer.Deserialize<List<string>>(result);

            if (models != null)
            {
                foreach (var model in models)
                {
                    Console.WriteLine(model);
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