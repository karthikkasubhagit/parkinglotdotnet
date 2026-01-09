namespace ParkingLot.Models;

public class ParkingLot : BaseModel
{
    public List<ParkingFloor> ParkingFloors { get; set; } = new();
    public List<Gate> Gates { get; set; } = new();
    public string? Name { get; set; }
    public string? Address { get; set; }
}
