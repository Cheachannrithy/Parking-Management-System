namespace ParkingManagementSystem.Services;

public static class FeeCalculator
{
    // Every started hour is charged, with a minimum of one hour.
    public static decimal Calculate(DateTime entry, DateTime exit, decimal hourlyRate, out int hours)
    {
        var minutes = (exit - entry).TotalMinutes;
        hours = Math.Max(1, (int)Math.Ceiling(minutes / 60.0));
        return hours * hourlyRate;
    }
}
