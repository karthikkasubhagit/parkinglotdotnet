using ParkingLot.Models;

namespace ParkingLot.Dtos;

public class GenerateTicketResponseDto
{
    public Ticket? Ticket { get; set; }
    public ResponseStatus ResponseStatus { get; set; }
}
