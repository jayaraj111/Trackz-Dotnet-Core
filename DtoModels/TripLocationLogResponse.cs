namespace AdminDashboard.DtoModels;

public class TripLocationLogResponse
{
    public long Id { get; set; }
    public int TripId { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public DateTime LoggedAt { get; set; }
}
