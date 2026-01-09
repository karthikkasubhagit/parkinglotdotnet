using ParkingLot.Exceptions;
using ParkingLot.Models;

namespace ParkingLot.Services;

public interface TicketService
{
    Ticket GenerateTicket(int gateId, string registrationNumber, string vehicleType);
}
