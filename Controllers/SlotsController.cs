using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingManagementSystem.Data;
using ParkingManagementSystem.Models;

namespace ParkingManagementSystem.Controllers;

public class SlotsController : Controller
{
    private readonly ParkingDbContext _db;
    public SlotsController(ParkingDbContext db) => _db = db;

    // Admin and Staff can both view the slot list
    public async Task<IActionResult> Index()
    {
        return View(await _db.Slots.OrderBy(s => s.SlotNumber).ToListAsync());
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new ParkingSlot());

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ParkingSlot slot)
    {
        slot.SlotNumber = (slot.SlotNumber ?? "").Trim();
        slot.Status = "Available";

        if (await _db.Slots.AnyAsync(s => s.SlotNumber == slot.SlotNumber))
            ModelState.AddModelError(nameof(slot.SlotNumber), "This slot number already exists.");

        if (!ModelState.IsValid) return View(slot);

        _db.Slots.Add(slot);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var slot = await _db.Slots.FindAsync(id);
        if (slot == null) return NotFound();

        if (slot.Status == "Occupied")
        {
            TempData["Error"] = "This slot is occupied. Check the vehicle out before editing it.";
            return RedirectToAction(nameof(Index));
        }
        return View(slot);
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ParkingSlot slot)
    {
        var existing = await _db.Slots.FindAsync(slot.Id);
        if (existing == null) return NotFound();

        if (existing.Status == "Occupied")
        {
            TempData["Error"] = "This slot is occupied. Check the vehicle out before editing it.";
            return RedirectToAction(nameof(Index));
        }

        slot.SlotNumber = (slot.SlotNumber ?? "").Trim();
        if (await _db.Slots.AnyAsync(s => s.SlotNumber == slot.SlotNumber && s.Id != slot.Id))
            ModelState.AddModelError(nameof(slot.SlotNumber), "This slot number already exists.");

        if (!ModelState.IsValid) return View(slot);

        existing.SlotNumber = slot.SlotNumber;
        existing.Zone = slot.Zone ?? "";
        existing.VehicleType = slot.VehicleType;
        existing.Status = slot.Status == "Maintenance" ? "Maintenance" : "Available";

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var slot = await _db.Slots.FindAsync(id);
        return slot == null ? NotFound() : View(slot);
    }

    [Authorize(Roles = "Admin"), HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var slot = await _db.Slots.FindAsync(id);
        if (slot == null) return NotFound();

        if (await _db.Records.AnyAsync(r => r.ParkingSlotId == id))
        {
            TempData["Error"] = "This slot cannot be deleted because it has parking history. Set it to Maintenance instead.";
            return RedirectToAction(nameof(Index));
        }

        _db.Slots.Remove(slot);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
