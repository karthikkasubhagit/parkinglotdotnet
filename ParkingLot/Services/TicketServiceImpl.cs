using ParkingLot.Exceptions;
using ParkingLot.Models;
using ParkingLot.Repositories;
using ParkingLot.Strategies.Assignment;

namespace ParkingLot.Services;

public class TicketServiceImpl : TicketService
{
    private readonly GateRepository _gateRepository;
    private readonly VehicleRepository _vehicleRepository;
    private readonly SpotAssignmentStrategy _spotAssignmentStrategy;
    private readonly ParkingLotRepository _parkingLotRepository;
    private readonly TicketRepository _ticketRepository;

    public TicketServiceImpl(
        GateRepository gateRepository,
        VehicleRepository vehicleRepository,
        SpotAssignmentStrategy spotAssignmentStrategy,
        ParkingLotRepository parkingLotRepository,
        TicketRepository ticketRepository)
    {
        _gateRepository = gateRepository;
        _vehicleRepository = vehicleRepository;
        _spotAssignmentStrategy = spotAssignmentStrategy;
        _parkingLotRepository = parkingLotRepository;
        _ticketRepository = ticketRepository;
    }

    public Ticket GenerateTicket(int gateId, string registrationNumber, string vehicleType)
    {
        var gate = _gateRepository.FindById(gateId);
        if (gate == null)
        {
            throw new InvalidGateException("Invalid gate id");
        }

        if (gate.Type == GateType.EXIT)
        {
            throw new InvalidGateException("Vehicle trying to enter from exit gate");
        }

        var vehicle = _vehicleRepository.GetVehicleByRegistrationNumber(registrationNumber);
        if (vehicle == null)
        {
            vehicle = new Vehicle
            {
                RegistrationNumber = registrationNumber,
                VehicleType = Enum.Parse<VehicleType>(vehicleType)
            };
            vehicle = _vehicleRepository.Save(vehicle);
        }

        var parkingLot = _parkingLotRepository.GetParkingLotByGateId(gateId);
        if (parkingLot == null)
        {
            throw new InvalidParkingLotException("Invalid parking lot id");
        }

        var parkingSpot = _spotAssignmentStrategy.AssignSpot(parkingLot, Enum.Parse<VehicleType>(vehicleType));
        if (parkingSpot == null)
        {
            throw new ParkingSpotNotAvailableException("No parking spot available");
        }

        var ticket = new Ticket
        {
            Vehicle = vehicle,
            EntryTime = DateTime.Now,
            ParkingSpot = parkingSpot,
            Gate = gate,
            ParkingAttendant = gate.ParkingAttendant
        };

        return _ticketRepository.Save(ticket);
    }
}
