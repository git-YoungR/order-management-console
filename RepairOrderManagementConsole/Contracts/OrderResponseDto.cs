using RepairOrderManagementConsole.Enums;

namespace RepairOrderManagementConsole.Contracts;

public class OrderResponseDto
{
    public Guid Id { get; set; }
    public List<CustomerResponseDto> Customers { get; set; }
    public List<VehicleResponseDto> Vehicles { get; set; }
    public OrderStatus Status { get; set; }
    public string StatusName => Status.ToString();
    public OrderType Type { get; set; }
    public string TypeName => Type.ToString();
    public DateTime RequestedAt { get; set; }
    public DateTime RequestedDate { get; set; }
}