using System.Text.Json;
using RepairOrderManagementConsole.Commands.Common;
using RepairOrderManagementConsole.Common;

namespace RepairOrderManagementConsole.Commands;

public class Help : ICommand
{

    public Help()
    {
    }

    public string Name => "Help";
    public string Description => "Lists all available commands";
    public async Task ExecuteAsync(string[] args)
    {
        Console.WriteLine("Available commands:");
        Console.WriteLine("GetCustomers");
        Console.WriteLine("GetMakers");
        Console.WriteLine("GetModels");
        Console.WriteLine("GetOrders");
        Console.WriteLine("GetVehicles");
        Console.WriteLine("SearchOrders");
        Console.WriteLine("AddCustomer");
        Console.WriteLine("AddOrder");
        Console.WriteLine("AddVehicle");
    }
}