namespace AdminDashboard.Models;

public class TripLocationLog
{
    public long TripLocationLogId { get; set; }

    public int TripId { get; set; }
    public int CompanyId { get; set; }
    public int DriverId { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
    public Trip? Trip { get; set; }
}