using ParkingLot.Controllers;
using ParkingLot.Dtos;
using ParkingLot.Models;
using ParkingLot.Repositories;
using ParkingLot.Services;
using ParkingLot.Strategies.Assignment;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var gateRepository = new InMemoryGateRepositoryImpl();
var vehicleRepository = new InMemoryVehicleRepositoryImpl();
var parkingLotRepository = new InMemoryParkingLotRepositoryImpl();
var ticketRepository = new InMemoryTicketRepositoryImpl();
var spotAssignmentStrategy = new EqualDistributionAssignmentStrategy();

var ticketService = new TicketServiceImpl(
    gateRepository,
    vehicleRepository,
    spotAssignmentStrategy,
    parkingLotRepository,
    ticketRepository);

var ticketController = new TicketController(ticketService);

SeedParkingLot(parkingLotRepository, gateRepository);

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/tickets", (GenerateTicketRequestDto request) =>
{
    var response = ticketController.GenerateTicket(request);
    return response.ResponseStatus == ResponseStatus.SUCCESS
        ? Results.Ok(response)
        : Results.BadRequest(response);
});

app.Run();

static void SeedParkingLot(ParkingLotRepository parkingLotRepository, GateRepository gateRepository)
{
    var parkingSpotId = 1;
    var parkingFloorId = 1;
    var parkingFloors = new List<ParkingFloor>();

    for (var i = 0; i < 2; i++)
    {
        var spots = new List<ParkingSpot>();
        for (var j = 0; j < 2; j++)
        {
            parkingSpotId++;
            spots.Add(new ParkingSpot
            {
                Id = parkingSpotId,
                SupportedVehicleType = VehicleType.CAR,
                Status = ParkingSpotStatus.AVAILABLE,
                Number = parkingSpotId
            });
        }

        parkingFloors.Add(new ParkingFloor
        {
            Id = parkingFloorId++,
            Spots = spots,
            FloorNumber = parkingFloorId - 1,
            Status = FloorStatus.OPERATIONAL
        });
    }

    var gates = new List<Gate>();
    var parkingAttendantId = 1;
    var parkingAttendant = new ParkingAttendant
    {
        Id = parkingAttendantId,
        Name = parkingAttendantId.ToString(),
        Email = $"{parkingAttendantId}@gmail.com"
    };

    var gate = new Gate
    {
        Id = parkingAttendantId,
        Name = parkingAttendantId.ToString(),
        Type = GateType.ENTRY,
        ParkingAttendant = parkingAttendant
    };
    gates.Add(gate);

    var parkingLot = new ParkingLot.Models.ParkingLot
    {
        Id = 1,
        ParkingFloors = parkingFloors,
        Gates = gates,
        Name = "Demo Parking Lot",
        Address = "Bangalore"
    };

    parkingLotRepository.Save(parkingLot);
    foreach (var parkingGate in gates)
    {
        gateRepository.Save(parkingGate);
    }
}
