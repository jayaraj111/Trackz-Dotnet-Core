namespace AdminDashboard.DtoModels;

public class VehicleDto
{
    public int VehicleId { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public string? BeaconId { get; set; }
}
