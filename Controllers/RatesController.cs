using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingManagementSystem.Data;
using ParkingManagementSystem.Models;

namespace ParkingManagementSystem.Controllers;

[Authorize(Roles = "Admin")]
public class RatesController : Controller
{
    private readonly ParkingDbContext _db;
    public RatesController(ParkingDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        return View(await _db.Rates.OrderBy(r => r.VehicleType).ToListAsync());
    }

    public async Task<IActionResult> Edit(int id)
    {
        var rate = await _db.Rates.FindAsync(id);
        return rate == null ? NotFound() : View(rate);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ParkingRate rate)
    {
        if (!ModelState.IsValid) return View(rate);

        var existing = await _db.Rates.FindAsync(rate.Id);
        if (existing == null) return NotFound();

        existing.HourlyRate = rate.HourlyRate;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
