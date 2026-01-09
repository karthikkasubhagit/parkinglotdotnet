using ParkingLot.Models;

namespace ParkingLot.Repositories;

public interface TicketRepository
{
    Ticket Save(Ticket ticket);
    Ticket? GetTicketById(long ticketId);
}
