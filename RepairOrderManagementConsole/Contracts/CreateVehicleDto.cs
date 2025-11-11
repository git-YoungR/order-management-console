using System.ComponentModel.DataAnnotations;
using RepairOrderManagementConsole.Enums;

namespace RepairOrderManagementConsole.Contracts;

public class CreateVehicleDto
{
    [Required]
    public string Model { get; set; }
    [Required]
    public string Maker { get; set; }
    [Required]
    public VehicleType Type { get; set; }
    [Range(1900, 9999, ErrorMessage = "Year must be a 4-digit number greater than 1900.")]
    public int Year { get; set; }
}