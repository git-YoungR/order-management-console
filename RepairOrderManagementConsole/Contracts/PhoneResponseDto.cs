using RepairOrderManagementConsole.Enums;

namespace RepairOrderManagementConsole.Contracts;

public class PhoneResponseDto
{
    public string Number { get; set; }
    public PhoneType Type { get; set; }
    public string TypeName => Type.ToString();
}