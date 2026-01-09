using ParkingLot.Dtos;
using ParkingLot.Services;

namespace ParkingLot.Controllers;

public class TicketController
{
    private readonly TicketService _ticketService;

    public TicketController(TicketService ticketService)
    {
        _ticketService = ticketService;
    }

    public GenerateTicketResponseDto GenerateTicket(GenerateTicketRequestDto requestDto)
    {
        var responseDto = new GenerateTicketResponseDto();
        try
        {
            var ticket = _ticketService.GenerateTicket(
                requestDto.GateId,
                requestDto.RegistrationNumber ?? string.Empty,
                requestDto.VehicleType ?? string.Empty);
            responseDto.ResponseStatus = ResponseStatus.SUCCESS;
            responseDto.Ticket = ticket;
        }
        catch (Exception)
        {
            responseDto.ResponseStatus = ResponseStatus.FAILURE;
        }

        return responseDto;
    }
}
