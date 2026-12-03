namespace ParkingManagementSystem.Models;

public class DashboardViewModel
{
    public int TotalSlots { get; set; }
    public int AvailableSlots { get; set; }
    public int OccupiedSlots { get; set; }
    public int MaintenanceSlots { get; set; }
    public decimal TodayIncome { get; set; }
    public int TodayEntries { get; set; }
    public List<ParkingSlot> Slots { get; set; } = new();
    public Dictionary<int, string> PlateBySlot { get; set; } = new();
    public List<ParkingRecord> Recent { get; set; } = new();
}

public class CheckOutViewModel
{
    public ParkingRecord Record { get; set; } = new();
    public DateTime ExitTime { get; set; }
    public int Hours { get; set; }
    public decimal Rate { get; set; }
    public decimal Fee { get; set; }
}

public class DailyReportRow
{
    public DateTime Date { get; set; }
    public int Vehicles { get; set; }
    public decimal Income { get; set; }
}

public class ReportViewModel
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public List<DailyReportRow> Rows { get; set; } = new();
    public int TotalVehicles { get; set; }
    public decimal TotalIncome { get; set; }
    public Dictionary<string, decimal> IncomeByType { get; set; } = new();
}
