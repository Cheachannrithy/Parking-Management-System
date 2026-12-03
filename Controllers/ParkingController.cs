using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingManagementSystem.Data;
using ParkingManagementSystem.Models;
using ParkingManagementSystem.Services;

namespace ParkingManagementSystem.Controllers;

public class ParkingController : Controller
{
    private readonly ParkingDbContext _db;
    public ParkingController(ParkingDbContext db) => _db = db;

    // Vehicles that are parked right now
    public async Task<IActionResult> Index(string? search)
    {
        var q = _db.Records.Include(r => r.ParkingSlot).Where(r => r.ExitTime == null);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(r => r.PlateNumber.Contains(search) || r.OwnerName.Contains(search));

        ViewBag.Search = search;
        return View(await q.OrderBy(r => r.EntryTime).ToListAsync());
    }

    // Completed visits
    public async Task<IActionResult> History(string? search, DateTime? from, DateTime? to)
    {
        var q = _db.Records.Include(r => r.ParkingSlot).Where(r => r.ExitTime != null);

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(r => r.PlateNumber.Contains(search) || r.OwnerName.Contains(search));

        if (from.HasValue)
        {
            var start = from.Value.Date;
            q = q.Where(r => r.ExitTime >= start);
        }
        if (to.HasValue)
        {
            var end = to.Value.Date.AddDays(1);
            q = q.Where(r => r.ExitTime < end);
        }

        ViewBag.Search = search;
        ViewBag.From = from?.ToString("yyyy-MM-dd");
        ViewBag.To = to?.ToString("yyyy-MM-dd");
        return View(await q.OrderByDescending(r => r.ExitTime).Take(200).ToListAsync());
    }

    public async Task<IActionResult> CheckIn()
    {
        ViewBag.Slots = await _db.Slots
            .Where(s => s.Status == "Available")
            .OrderBy(s => s.SlotNumber)
            .ToListAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(string? plateNumber, string? vehicleType, string? ownerName, string? phone, int slotId)
    {
        var plate = (plateNumber ?? "").Trim().ToUpper();

        if (plate == "" || plate.Length > 20 || string.IsNullOrWhiteSpace(vehicleType))
        {
            TempData["Error"] = "Please enter a plate number (up to 20 characters) and choose a vehicle type.";
            return RedirectToAction(nameof(CheckIn));
        }

        if (await _db.Records.AnyAsync(r => r.PlateNumber == plate && r.ExitTime == null))
        {
            TempData["Error"] = $"Vehicle {plate} is already parked.";
            return RedirectToAction(nameof(CheckIn));
        }

        var slot = await _db.Slots.FindAsync(slotId);
        if (slot == null || slot.Status != "Available" || slot.VehicleType != vehicleType)
        {
            TempData["Error"] = "Please choose an available slot that matches the vehicle type.";
            return RedirectToAction(nameof(CheckIn));
        }

        _db.Records.Add(new ParkingRecord
        {
            PlateNumber = plate,
            VehicleType = vehicleType,
            OwnerName = (ownerName ?? "").Trim(),
            Phone = (phone ?? "").Trim(),
            ParkingSlotId = slot.Id,
            EntryTime = DateTime.Now,
            CheckedInBy = User.Identity?.Name ?? ""
        });
        slot.Status = "Occupied";
        await _db.SaveChangesAsync();

        TempData["Success"] = $"{plate} checked in to slot {slot.SlotNumber}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> CheckOut(int id)
    {
        var record = await _db.Records.Include(r => r.ParkingSlot).FirstOrDefaultAsync(r => r.Id == id);
        if (record == null) return NotFound();
        if (record.ExitTime != null) return RedirectToAction(nameof(Receipt), new { id });

        var rate = await _db.Rates.FirstOrDefaultAsync(r => r.VehicleType == record.VehicleType);
        if (rate == null)
        {
            TempData["Error"] = $"No hourly rate is set for {record.VehicleType}. Ask an admin to add one.";
            return RedirectToAction(nameof(Index));
        }

        var now = DateTime.Now;
        var fee = FeeCalculator.Calculate(record.EntryTime, now, rate.HourlyRate, out var hours);

        return View(new CheckOutViewModel
        {
            Record = record,
            ExitTime = now,
            Hours = hours,
            Rate = rate.HourlyRate,
            Fee = fee
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOut(int id, string? paymentMethod)
    {
        var record = await _db.Records.Include(r => r.ParkingSlot).FirstOrDefaultAsync(r => r.Id == id);
        if (record == null) return NotFound();
        if (record.ExitTime != null) return RedirectToAction(nameof(Receipt), new { id });

        var rate = await _db.Rates.FirstOrDefaultAsync(r => r.VehicleType == record.VehicleType);
        if (rate == null)
        {
            TempData["Error"] = $"No hourly rate is set for {record.VehicleType}. Ask an admin to add one.";
            return RedirectToAction(nameof(Index));
        }

        var now = DateTime.Now;
        record.Fee = FeeCalculator.Calculate(record.EntryTime, now, rate.HourlyRate, out var hours);
        record.HoursCharged = hours;
        record.ExitTime = now;
        record.PaymentMethod = AppConstants.PaymentMethods.Contains(paymentMethod ?? "") ? paymentMethod : "Cash";

        if (record.ParkingSlot != null)
            record.ParkingSlot.Status = "Available";

        await _db.SaveChangesAsync();

        TempData["Success"] = $"{record.PlateNumber} checked out. Payment recorded.";
        return RedirectToAction(nameof(Receipt), new { id });
    }

    public async Task<IActionResult> Receipt(int id)
    {
        var record = await _db.Records.Include(r => r.ParkingSlot).FirstOrDefaultAsync(r => r.Id == id);
        if (record == null) return NotFound();
        if (record.ExitTime == null) return RedirectToAction(nameof(Index));
        return View(record);
    }
}
