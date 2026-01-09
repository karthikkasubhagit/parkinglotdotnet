namespace ParkingLot.Models;

public class Gate : BaseModel
{
    public string? Name { get; set; }
    public GateType Type { get; set; }
    public ParkingAttendant? ParkingAttendant { get; set; }
}
