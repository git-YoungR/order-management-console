using System.Text;
using System.Text.Json;
using RepairOrderManagementConsole.Commands.Common;
using RepairOrderManagementConsole.Common;
using RepairOrderManagementConsole.Contracts;
using RepairOrderManagementConsole.Enums;

namespace RepairOrderManagementConsole.Commands
{
    public class AddOrder : ICommand
    {
        private readonly HttpClient _httpClient;
        private readonly string _url;

        public AddOrder(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _url = "api/orders";
        }

        public string Name => "AddOrder";

        public string Description =>
            "Usage: AddOrder -c <CustomerId1,CustomerId2> -v <VehicleId1,VehicleId2> [-o <OrderType>] [-d <yyyy-MM-ddTHH:mm:ss>]";

        public async Task ExecuteAsync(string[] args)
        {
            var customerIdsInput = args.GetArgValue("-c");
            var vehicleIdsInput = args.GetArgValue("-v");
            var orderTypeInput = args.GetArgValue("-o") ?? "Repair";
            var dateInput = args.GetArgValue("-d") ?? DateTime.UtcNow.ToString("s");

            if (string.IsNullOrWhiteSpace(customerIdsInput) || string.IsNullOrWhiteSpace(vehicleIdsInput))
            {
                Console.WriteLine(Description);
                return;
            }

            if (!Enum.TryParse<OrderType>(orderTypeInput, true, out var orderType))
            {
                Console.WriteLine($"Invalid order type: {orderTypeInput}");
                return;
            }

            if (!DateTime.TryParse(dateInput, out var date))
            {
                Console.WriteLine($"Invalid date format: {dateInput}");
                return;
            }

            try
            {
                var customerIds = customerIdsInput.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(Guid.Parse)
                    .ToList();

                var vehicleIds = vehicleIdsInput.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(Guid.Parse)
                    .ToList();

                var dto = new CreateOrderDto
                {
                    CustomerIds = customerIds,
                    VehicleIds = vehicleIds,
                    OrderType = orderType,
                    Date = date
                };

                var json = JsonSerializer.Serialize(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(_url, content);
                if (!response.IsSuccessStatusCode)
                {
                    await response.PrintAbpErrorAsync();
                    return;
                }

                Console.WriteLine("Order created successfully.");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Invalid GUID format: {ex.Message}");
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
}