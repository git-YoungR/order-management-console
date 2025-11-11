using System.Text;
using System.Text.Json;
using RepairOrderManagementConsole.Commands.Common;
using RepairOrderManagementConsole.Common;
using RepairOrderManagementConsole.Contracts;
using RepairOrderManagementConsole.Enums;

namespace RepairOrderManagementConsole.Commands;

public class AddVehicle : ICommand
{
    private readonly HttpClient _httpClient;
    private readonly string _url;

    public AddVehicle(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _url = "api/vehicles";
    }

    public string Name => "AddVehicle";
    public string Description => "Usage: AddVehicle -y <Year> -ma <Make> -m <Model> [-t <VehicleType>]";
    public async Task ExecuteAsync(string[] args)
    {
        var year = args.GetArgValue("-y");
        var make = args.GetArgValue("-ma");
        var model = args.GetArgValue("-m");
        var vehicleTypeString = args.GetArgValue("-t") ?? "Sedan";

        if (string.IsNullOrWhiteSpace(year) ||
            string.IsNullOrWhiteSpace(make) ||
            string.IsNullOrWhiteSpace(model))
        {
            Console.WriteLine(Description);
            return;
        }

        if (!Enum.TryParse<VehicleType>(vehicleTypeString, true, out var vehicleType))
        {
            Console.WriteLine($"Invalid vehicle type: {vehicleTypeString}");
            return;
        }

        var dto = new CreateVehicleDto
        {
            Year = int.Parse(year),
            Maker = make,
            Model = model,
            Type = vehicleType
        };

        try
        {
            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_url, content);
            if (!response.IsSuccessStatusCode)
            {
                await response.PrintAbpErrorAsync();
                return;
            }

            Console.WriteLine("Vehicle added successfully.");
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