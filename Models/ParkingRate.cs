using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingManagementSystem.Models;

public class ParkingRate
{
    public int Id { get; set; }

    [Required, StringLength(20), Display(Name = "Vehicle Type")]
    public string VehicleType { get; set; } = "";

    [Range(0, 100000), Column(TypeName = "decimal(10,2)"), Display(Name = "Rate per Hour")]
    public decimal HourlyRate { get; set; }
}
