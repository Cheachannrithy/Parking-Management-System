using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingManagementSystem.Data;
using ParkingManagementSystem.Models;

namespace ParkingManagementSystem.Controllers;

[Authorize(Roles = "Admin")]
public class ReportsController : Controller
{
    private readonly ParkingDbContext _db;
    public ReportsController(ParkingDbContext db) => _db = db;

    public async Task<IActionResult> Index(DateTime? from, DateTime? to)
    {
        var f = (from ?? DateTime.Today.AddDays(-6)).Date;
        var t = (to ?? DateTime.Today).Date;
        if (t < f) (f, t) = (t, f);
        var end = t.AddDays(1);

        var records = await _db.Records
            .Where(r => r.ExitTime != null && r.ExitTime >= f && r.ExitTime < end)
            .ToListAsync();

        var vm = new ReportViewModel
        {
            From = f,
            To = t,
            Rows = records
                .GroupBy(r => r.ExitTime!.Value.Date)
                .OrderByDescending(g => g.Key)
                .Select(g => new DailyReportRow
                {
                    Date = g.Key,
                    Vehicles = g.Count(),
                    Income = g.Sum(x => x.Fee ?? 0m)
                })
                .ToList(),
            TotalVehicles = records.Count,
            TotalIncome = records.Sum(r => r.Fee ?? 0m),
            IncomeByType = records
                .GroupBy(r => r.VehicleType)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Fee ?? 0m))
        };

        return View(vm);
    }
}
