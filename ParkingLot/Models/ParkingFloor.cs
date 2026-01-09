namespace ParkingLot.Models;

public class ParkingFloor : BaseModel
{
    public List<ParkingSpot> Spots { get; set; } = new();
    public int FloorNumber { get; set; }
    public FloorStatus Status { get; set; }
}
