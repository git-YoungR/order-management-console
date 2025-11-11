using System.Text.Json;
using RepairOrderManagementConsole.Commands.Common;
using RepairOrderManagementConsole.Common;
using RepairOrderManagementConsole.Contracts;

namespace RepairOrderManagementConsole.Commands;

public class GetCustomers : ICommand
{
    private readonly HttpClient _httpClient;
    private readonly string _url;

    public GetCustomers(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _url = "api/customers";
    }

    public string Name => "GetCustomers";
    public string Description => "Get all customers from the API";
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
            var customers = JsonSerializer.Deserialize<List<CustomerResponseDto>>(result, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (customers != null)
            {
                foreach (var customer in customers)
                {
                    var phoneNumbers = customer.Phones != null && customer.Phones.Any()
                        ? string.Join(", ", customer.Phones.Select(p => p.Number))
                        : "No phones";

                    Console.WriteLine(
                        $"{customer.Id} | {customer.FirstName} {customer.LastName} | Phones: {phoneNumbers}");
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