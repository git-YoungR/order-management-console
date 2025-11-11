namespace RepairOrderManagementConsole.Contracts;

public class CustomerResponseDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public IList<PhoneResponseDto> Phones { get; set; }
}