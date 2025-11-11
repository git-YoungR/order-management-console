using RepairOrderManagementConsole.Enums;

namespace RepairOrderManagementConsole.Contracts;

public class CreateCustomerDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public PhoneType PhoneType { get; set; }
}