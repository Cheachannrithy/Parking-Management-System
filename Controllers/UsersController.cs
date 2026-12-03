using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingManagementSystem.Data;
using ParkingManagementSystem.Models;
using ParkingManagementSystem.Services;

namespace ParkingManagementSystem.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly ParkingDbContext _db;
    public UsersController(ParkingDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.CurrentUserId = CurrentUserId();
        return View(await _db.Users.OrderBy(u => u.Role).ThenBy(u => u.FullName).ToListAsync());
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string? fullName, string? username, string? password, string? role)
    {
        var name = (fullName ?? "").Trim();
        var login = (username ?? "").Trim();

        if (name == "" || login == "" || string.IsNullOrEmpty(password) || !AppConstants.Roles.Contains(role ?? ""))
        {
            TempData["Error"] = "Please fill in every field and choose a role.";
            return RedirectToAction(nameof(Create));
        }
        if (password.Length < 6)
        {
            TempData["Error"] = "Password must be at least 6 characters.";
            return RedirectToAction(nameof(Create));
        }
        if (await _db.Users.AnyAsync(u => u.Username == login))
        {
            TempData["Error"] = "That username is already taken.";
            return RedirectToAction(nameof(Create));
        }

        _db.Users.Add(new AppUser
        {
            FullName = name,
            Username = login,
            PasswordHash = PasswordHelper.Hash(password),
            Role = role!,
            IsActive = true
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        if (id == CurrentUserId())
        {
            TempData["Error"] = "You cannot disable your own account.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ResetPassword(int id)
    {
        var user = await _db.Users.FindAsync(id);
        return user == null ? NotFound() : View(user);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(int id, string? newPassword)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
        {
            TempData["Error"] = "Password must be at least 6 characters.";
            return RedirectToAction(nameof(ResetPassword), new { id });
        }

        user.PasswordHash = PasswordHelper.Hash(newPassword);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Password updated for {user.Username}.";
        return RedirectToAction(nameof(Index));
    }

    private int CurrentUserId()
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
    }
}
