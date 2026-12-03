using System.ComponentModel.DataAnnotations;

namespace ParkingManagementSystem.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required, StringLength(50)]
    public string Username { get; set; } = "";

    [Required, StringLength(200)]
    public string PasswordHash { get; set; } = "";

    [Required, StringLength(20)]
    public string Role { get; set; } = "Staff";

    public bool IsActive { get; set; } = true;
}
