using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingManagementSystem.Models;

public class ParkingRecord
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    public string PlateNumber { get; set; } = "";

    [Required, StringLength(20)]
    public string VehicleType { get; set; } = "Car";

    [StringLength(100)]
    public string OwnerName { get; set; } = "";

    [StringLength(30)]
    public string Phone { get; set; } = "";

    public int ParkingSlotId { get; set; }

    public DateTime EntryTime { get; set; } = DateTime.Now;

    public DateTime? ExitTime { get; set; }

    public int? HoursCharged { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? Fee { get; set; }

    [StringLength(30)]
    public string? PaymentMethod { get; set; }

    [StringLength(50)]
    public string CheckedInBy { get; set; } = "";

    public ParkingSlot? ParkingSlot { get; set; }
}
