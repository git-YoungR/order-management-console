using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using RepairOrderManagementConsole.Commands;
using RepairOrderManagementConsole.Commands.Common;
using RepairOrderManagementConsole.Services;

public class Program
{
    public static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder()
            .ConfigureLogging(logging =>
            {
                logging.SetMinimumLevel(LogLevel.Warning);
            })
            .ConfigureServices((_, services) =>
            {
                services.AddServices();
            })
            .Build();
        
        var manager = host.Services.GetRequiredService<CommandManager>();

        Console.WriteLine("Type 'exit' to quit.");

        /*
            addvehicle -y 2025 -ma toyota -m corolla -t sedan
            addcustomer -f alice -l baker -p 2221112222
            addorder -c ecdf2a9f-8829-45f4-83ae-c66320765eaf -v f806a558-7187-4527-bf4e-8feffb6a1af4
        */
        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine();

            if (input?.Trim().ToLower() == "exit")
            {
                break;
            }

            if (!string.IsNullOrWhiteSpace(input))
                await manager.ExecuteAsync(input);
        }

        Console.WriteLine("Exiting");
    }
}