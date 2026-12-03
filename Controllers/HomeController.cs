using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingManagementSystem.Data;
using ParkingManagementSystem.Models;

namespace ParkingManagementSystem.Controllers;

public class HomeController : Controller
{
    private readonly ParkingDbContext _db;
    public HomeController(ParkingDbContext db) => _db = db;

    public async Task<IActionResult> Dashboard()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        var slots = await _db.Slots.OrderBy(s => s.SlotNumber).ToListAsync();
        var active = await _db.Records.Where(r => r.ExitTime == null).ToListAsync();

        var vm = new DashboardViewModel
        {
            TotalSlots = slots.Count,
            AvailableSlots = slots.Count(s => s.Status == "Available"),
            OccupiedSlots = slots.Count(s => s.Status == "Occupied"),
            MaintenanceSlots = slots.Count(s => s.Status == "Maintenance"),
            TodayIncome = await _db.Records
                .Where(r => r.ExitTime != null && r.ExitTime >= today && r.ExitTime < tomorrow)
                .SumAsync(r => r.Fee ?? 0m),
            TodayEntries = await _db.Records
                .CountAsync(r => r.EntryTime >= today && r.EntryTime < tomorrow),
            Slots = slots,
            PlateBySlot = active
                .GroupBy(r => r.ParkingSlotId)
                .ToDictionary(g => g.Key, g => g.First().PlateNumber),
            Recent = await _db.Records
                .Include(r => r.ParkingSlot)
                .OrderByDescending(r => r.EntryTime)
                .Take(8)
                .ToListAsync()
        };

        return View(vm);
    }

    [AllowAnonymous]
    public IActionResult Error() => View();
}
