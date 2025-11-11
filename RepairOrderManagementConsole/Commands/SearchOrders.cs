using System.Text.Json;
using RepairOrderManagementConsole.Commands.Common;
using RepairOrderManagementConsole.Contracts;
using RepairOrderManagementConsole.Common;

namespace RepairOrderManagementConsole.Commands;

public class SearchOrders : ICommand
{
    private readonly HttpClient _httpClient;
    private readonly string _url;

    public SearchOrders(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _url = "api/orders/search";
    }

    public string Name => "SearchOrders";
    public string Description => "Usage: SearchOrders -l <LastName> (minimum 2 characters)";
    public async Task ExecuteAsync(string[] args)
    {
        var lastName = args.GetArgValue("-l");

        if (string.IsNullOrWhiteSpace(lastName) || lastName.Length < 2)
        {
            Console.WriteLine(Description);
            return;
        }

        try
        {
            var requestUrl = $"{_url}?lastName={Uri.EscapeDataString(lastName)}";
            var response = await _httpClient.GetAsync(requestUrl);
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

            if (orders != null && orders.Any())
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
            else
            {
                Console.WriteLine("No matching orders found.");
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