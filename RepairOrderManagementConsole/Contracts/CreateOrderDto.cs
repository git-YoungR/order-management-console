using RepairOrderManagementConsole.Enums;

namespace RepairOrderManagementConsole.Contracts;

public class CreateOrderDto
{
    public List<Guid> CustomerIds { get; set; }
    public List<Guid> VehicleIds { get; set; }
    public OrderType OrderType { get; set; } = OrderType.Repair;
    public DateTime Date { get; set; }
}