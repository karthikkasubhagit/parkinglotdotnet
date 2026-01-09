namespace ParkingLot.Models;

public class ParkingSpot : BaseModel
{
    public int Number { get; set; }
    public VehicleType SupportedVehicleType { get; set; }
    public ParkingSpotStatus Status { get; set; }
}
