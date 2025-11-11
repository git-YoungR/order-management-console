using RepairOrderManagementConsole.Enums;

namespace RepairOrderManagementConsole.Contracts;

public class VehicleResponseDto
{
    public Guid Id { get; set; }
    public string Model { get; set; }
    public string Maker { get; set; }
    public int Year { get; set; }
    public VehicleType Type { get; set; }
    public string TypeName => Type.ToString();
}