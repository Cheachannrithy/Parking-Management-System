using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ParkingManagementSystem.Models;

public class ParkingSlot
{
    public int Id { get; set; }

    [Required, StringLength(20), Display(Name = "Slot Number")]
    public string SlotNumber { get; set; } = "";

    [StringLength(50)]
    public string Zone { get; set; } = "";

    [Required, StringLength(20), Display(Name = "Vehicle Type")]
    public string VehicleType { get; set; } = "Car";

    // Available, Occupied or Maintenance
    [Required, StringLength(20)]
    public string Status { get; set; } = "Available";

    [ValidateNever]
    public ICollection<ParkingRecord> Records { get; set; } = new List<ParkingRecord>();
}
