using Microsoft.Extensions.DependencyInjection;
using RepairOrderManagementConsole.Commands;
using RepairOrderManagementConsole.Commands.Common;

namespace RepairOrderManagementConsole.Services;

public static class AppServices
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://localhost:44347")
        };

        services.AddSingleton(httpClient);
        services.AddTransient<Help>();
        services.AddTransient<ICommand>(sp => sp.GetRequiredService<Help>());
        
        services.AddTransient<GetMakers>();
        services.AddTransient<ICommand>(sp => sp.GetRequiredService<GetMakers>());
        
        services.AddTransient<GetModels>();
        services.AddTransient<ICommand>(sp => sp.GetRequiredService<GetModels>());
        
        services.AddTransient<GetVehicles>();
        services.AddTransient<ICommand>(sp => sp.GetRequiredService<GetVehicles>());
        
        services.AddTransient<GetCustomers>();
        services.AddTransient<ICommand>(sp => sp.GetRequiredService<GetCustomers>());

        services.AddTransient<GetOrders>();
        services.AddTransient<ICommand>(sp => sp.GetRequiredService<GetOrders>());
        
        services.AddTransient<AddCustomer>();
        services.AddTransient<ICommand>(sp => sp.GetRequiredService<AddCustomer>());
        
        services.AddTransient<AddVehicle>();
        services.AddTransient<ICommand>(sp => sp.GetRequiredService<AddVehicle>());
        
        services.AddTransient<AddOrder>();
        services.AddTransient<ICommand>(sp => sp.GetRequiredService<AddOrder>());
        
        services.AddTransient<SearchOrders>();
        services.AddTransient<ICommand>(sp => sp.GetRequiredService<SearchOrders>());
        
        services.AddSingleton<CommandManager>();

        return services;
    }

}