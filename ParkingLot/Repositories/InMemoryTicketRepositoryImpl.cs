using ParkingLot.Models;

namespace ParkingLot.Repositories;

public class InMemoryTicketRepositoryImpl : TicketRepository
{
    private readonly Dictionary<long, Ticket> _ticketMap = new();
    private static long _id = 0;

    public Ticket Save(Ticket ticket)
    {
        if (ticket.Id == 0)
        {
            ticket.Id = _id++;
        }

        _ticketMap[ticket.Id] = ticket;
        return ticket;
    }

    public Ticket? GetTicketById(long ticketId)
    {
        _ticketMap.TryGetValue(ticketId, out var ticket);
        return ticket;
    }
}
