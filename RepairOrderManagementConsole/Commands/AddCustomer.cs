using System.Text;
using System.Text.Json;
using RepairOrderManagementConsole.Commands.Common;
using RepairOrderManagementConsole.Common;
using RepairOrderManagementConsole.Contracts;
using RepairOrderManagementConsole.Enums;

namespace RepairOrderManagementConsole.Commands;

public class AddCustomer : ICommand
{
    private readonly HttpClient _httpClient;
    private readonly string _url;

    public AddCustomer(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _url = "api/customers";
    }

    public string Name => "AddCustomer";
    public string Description => "Usage: AddCustomer -f <FirstName> -l <LastName> -p <PhoneNumber> [-t <PhoneType>]";
    public async Task ExecuteAsync(string[] args)
    {
        var firstName = args.GetArgValue("-f");
        var lastName = args.GetArgValue("-l");
        var phoneNumber = args.GetArgValue("-p");
        var phoneTypeString = args.GetArgValue("-t") ?? "Personal";

        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(phoneNumber))
        {
            Console.WriteLine(Description);
            return;
        }

        if (!Enum.TryParse<PhoneType>(phoneTypeString, true, out var phoneType))
        {
            Console.WriteLine($"Invalid phone type: {phoneTypeString}");
            return;
        }

        var dto = new CreateCustomerDto
        {
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phoneNumber,
            PhoneType = phoneType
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

            Console.WriteLine("Customer added successfully.");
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