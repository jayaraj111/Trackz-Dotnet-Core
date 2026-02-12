using System.Text.Json.Serialization;

namespace AdminDashboard.Models;

public class Vehicle
{
    public int VehicleId { get; set; }
    public int CompanyId { get; set; }

    public string RegistrationNumber { get; set; } = string.Empty;
    public string? Model { get; set; }
    public DateTime? PermitExpiryDate { get; set; }
    public DateTime? InsuranceExpiryDate { get; set; }
    public DateTime? FitnessExpiryDate { get; set; }
    public string? BeaconId { get; set; }
    public string? Remarks { get; set; }
    public char Status { get; set; } = 'Y';
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;  
    public Company? Company { get; set; }
}
