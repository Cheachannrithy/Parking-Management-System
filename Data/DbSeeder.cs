using ParkingManagementSystem.Models;
using ParkingManagementSystem.Services;

namespace ParkingManagementSystem.Data;

public static class DbSeeder
{
    public static void Seed(ParkingDbContext db)
    {
        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new AppUser
                {
                    FullName = "System Admin",
                    Username = "admin",
                    PasswordHash = PasswordHelper.Hash("admin123"),
                    Role = "Admin"
                },
                new AppUser
                {
                    FullName = "Parking Attendant",
                    Username = "staff",
                    PasswordHash = PasswordHelper.Hash("staff123"),
                    Role = "Staff"
                });
        }

        if (!db.Rates.Any())
        {
            db.Rates.AddRange(
                new ParkingRate { VehicleType = "Car", HourlyRate = 2.00m },
                new ParkingRate { VehicleType = "Motorbike", HourlyRate = 1.00m });
        }

        if (!db.Slots.Any())
        {
            for (int i = 1; i <= 6; i++)
                db.Slots.Add(new ParkingSlot { SlotNumber = $"A-{i:00}", Zone = "Zone A", VehicleType = "Car" });

            for (int i = 1; i <= 4; i++)
                db.Slots.Add(new ParkingSlot { SlotNumber = $"B-{i:00}", Zone = "Zone B", VehicleType = "Motorbike" });
        }

        db.SaveChanges();
    }
}
