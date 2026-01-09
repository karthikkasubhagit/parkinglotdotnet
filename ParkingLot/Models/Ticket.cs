namespace ParkingLot.Models;

public class Ticket : BaseModel
{
    public Vehicle? Vehicle { get; set; }
    public DateTime EntryTime { get; set; }
    public ParkingSpot? ParkingSpot { get; set; }
    public Gate? Gate { get; set; }
    public ParkingAttendant? ParkingAttendant { get; set; }
}
