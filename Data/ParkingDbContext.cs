using Microsoft.EntityFrameworkCore;
using ParkingManagementSystem.Models;

namespace ParkingManagementSystem.Data;

public class ParkingDbContext : DbContext
{
    public ParkingDbContext(DbContextOptions<ParkingDbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<ParkingSlot> Slots => Set<ParkingSlot>();
    public DbSet<ParkingRate> Rates => Set<ParkingRate>();
    public DbSet<ParkingRecord> Records => Set<ParkingRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<ParkingSlot>()
            .HasIndex(s => s.SlotNumber)
            .IsUnique();

        modelBuilder.Entity<ParkingRate>()
            .HasIndex(r => r.VehicleType)
            .IsUnique();

        modelBuilder.Entity<ParkingRecord>()
            .HasOne(r => r.ParkingSlot)
            .WithMany(s => s.Records)
            .HasForeignKey(r => r.ParkingSlotId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
