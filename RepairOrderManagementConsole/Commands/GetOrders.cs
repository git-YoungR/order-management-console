using System.Text.Json;
using RepairOrderManagementConsole.Commands.Common;
using RepairOrderManagementConsole.Common;
using RepairOrderManagementConsole.Contracts;

namespace RepairOrderManagementConsole.Commands;

public class GetOrders : ICommand
{
    private readonly HttpClient _httpClient;
    private readonly string _url;

    public GetOrders(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _url = "api/orders";
    }

    public string Name => "GetOrders";
    public string Description => "Get all orders from the API";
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
            var orders = JsonSerializer.Deserialize<List<OrderResponseDto>>(result, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (orders != null)
            {
                foreach (var order in orders)
                {
                    var customers = order.Customers?.Any() == true
                        ? string.Join(", ", order.Customers.Select(c => $"{c.FirstName} {c.LastName}"))
                        : "No customers";

                    var vehicles = order.Vehicles?.Any() == true
                        ? string.Join(", ",
                            order.Vehicles.Select(v => $"{v.Year} {v.Model} ({v.Maker}) | {v.TypeName}"))
                        : "No vehicles";

                    Console.WriteLine($"Order: {order.Id} | {order.StatusName} | {order.TypeName}");
                    Console.WriteLine($"Sent date: {order.RequestedAt} UTC");
                    Console.WriteLine($"Booking request: {order.RequestedDate} UTC");
                    Console.WriteLine($"Customers: {customers}");
                    Console.WriteLine($"Vehicles: {vehicles}");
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