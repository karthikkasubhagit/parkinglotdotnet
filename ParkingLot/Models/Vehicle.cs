namespace ParkingLot.Models;

public class Vehicle : BaseModel
{
    public string? RegistrationNumber { get; set; }
    public VehicleType VehicleType { get; set; }
}
