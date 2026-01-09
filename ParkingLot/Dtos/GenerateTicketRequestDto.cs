namespace ParkingLot.Dtos;

public class GenerateTicketRequestDto
{
    public int GateId { get; set; }
    public string? RegistrationNumber { get; set; }
    public string? VehicleType { get; set; }
}
