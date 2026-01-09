using ParkingLot.Controllers;
using ParkingLot.Dtos;
using ParkingLot.Models;
using ParkingLot.Repositories;
using ParkingLot.Services;
using ParkingLot.Strategies.Assignment;
using Xunit;

namespace ParkingLot.Tests;

public class TicketControllerTests
{
    private GateRepository _gateRepository = null!;
    private VehicleRepository _vehicleRepository = null!;
    private SpotAssignmentStrategy _spotAssignmentStrategy = null!;
    private ParkingLotRepository _parkingLotRepository = null!;
    private TicketRepository _ticketRepository = null!;
    private TicketService _ticketService = null!;
    private TicketController _ticketController = null!;

    public TicketControllerTests()
    {
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        InitializeRepositories();
        InitializeSpotAssignmentStrategy();
        InitializeTicketService();
        InitializeTicketController();
    }

    private void InitializeRepositories()
    {
        _gateRepository = new InMemoryGateRepositoryImpl();
        _vehicleRepository = new InMemoryVehicleRepositoryImpl();
        _parkingLotRepository = new InMemoryParkingLotRepositoryImpl();
        _ticketRepository = new InMemoryTicketRepositoryImpl();
    }

    private void InitializeSpotAssignmentStrategy()
    {
        _spotAssignmentStrategy = new EqualDistributionAssignmentStrategy();
    }

    private void InitializeTicketService()
    {
        _ticketService = new TicketServiceImpl(
            _gateRepository,
            _vehicleRepository,
            _spotAssignmentStrategy,
            _parkingLotRepository,
            _ticketRepository);
    }

    private void InitializeTicketController()
    {
        _ticketController = new TicketController(_ticketService);
    }

    [Fact]
    public void TestIssueTicketWith1AvailableParkingSpot()
    {
        InsertDummyData(1, new Dictionary<VehicleType, int> { { VehicleType.CAR, 1 } }, 1, 1, "Bangalore");
        var requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1234",
            VehicleType = "CAR"
        };
        var responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.SUCCESS, responseDto.ResponseStatus);
        Assert.NotNull(responseDto.Ticket);
    }

    [Fact]
    public void TestIssueTicketWith2AvailableParkingSpots()
    {
        InsertDummyData(1, new Dictionary<VehicleType, int> { { VehicleType.CAR, 2 } }, 1, 1, "Bangalore");
        var requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1234",
            VehicleType = "CAR"
        };
        var responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.SUCCESS, responseDto.ResponseStatus);
        Assert.NotNull(responseDto.Ticket);

        requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1235",
            VehicleType = "CAR"
        };
        responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.SUCCESS, responseDto.ResponseStatus);
        Assert.NotNull(responseDto.Ticket);
    }

    [Fact]
    public void TestIssueTicketWithNoAvailableSpots()
    {
        InsertDummyData(1, new Dictionary<VehicleType, int> { { VehicleType.CAR, 1 } }, 1, 1, "Bangalore");
        var requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1234",
            VehicleType = "CAR"
        };
        var responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.SUCCESS, responseDto.ResponseStatus);
        Assert.NotNull(responseDto.Ticket);

        requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1235",
            VehicleType = "CAR"
        };
        responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.FAILURE, responseDto.ResponseStatus);
        Assert.Null(responseDto.Ticket);
    }

    [Fact]
    public void TestIssueTicketWithFromExitGate()
    {
        InsertDummyData(1, new Dictionary<VehicleType, int> { { VehicleType.CAR, 1 } }, 1, 1, "Bangalore");
        var requestDto = new GenerateTicketRequestDto
        {
            GateId = 2,
            RegistrationNumber = "KA-01-HH-1234",
            VehicleType = "CAR"
        };
        var responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.FAILURE, responseDto.ResponseStatus);
        Assert.Null(responseDto.Ticket);
    }

    [Fact]
    public void TestIssueTicketFromNonExistingGate()
    {
        InsertDummyData(1, new Dictionary<VehicleType, int> { { VehicleType.CAR, 1 } }, 1, 1, "Bangalore");
        var requestDto = new GenerateTicketRequestDto
        {
            GateId = 3,
            RegistrationNumber = "KA-01-HH-1234",
            VehicleType = "CAR"
        };
        var responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.FAILURE, responseDto.ResponseStatus);
        Assert.Null(responseDto.Ticket);
    }

    [Fact]
    public void TestIssueTicketWith3Floors2CarsOn1stAnd2ndFloorAnd1On3rdFloor()
    {
        InsertDummyData(3, new Dictionary<VehicleType, int> { { VehicleType.CAR, 2 } }, 1, 1, "Bangalore");
        var requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1234",
            VehicleType = "CAR"
        };
        var responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.SUCCESS, responseDto.ResponseStatus);
        Assert.NotNull(responseDto.Ticket);

        requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1235",
            VehicleType = "CAR"
        };
        responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.SUCCESS, responseDto.ResponseStatus);
        Assert.NotNull(responseDto.Ticket);

        requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1236",
            VehicleType = "CAR"
        };
        responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.SUCCESS, responseDto.ResponseStatus);
        Assert.NotNull(responseDto.Ticket);

        requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1237",
            VehicleType = "CAR"
        };
        responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.SUCCESS, responseDto.ResponseStatus);
        Assert.NotNull(responseDto.Ticket);

        requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1238",
            VehicleType = "CAR"
        };
        responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.SUCCESS, responseDto.ResponseStatus);
        Assert.NotNull(responseDto.Ticket);

        var parkingLot = _parkingLotRepository.GetParkingLotById(1);
        Assert.NotNull(parkingLot);
        var parkingFloor = parkingLot!.ParkingFloors.First(floor => floor.Id == 3);
        var count = 0;
        foreach (var spot in parkingFloor.Spots)
        {
            if (spot.Status == ParkingSpotStatus.AVAILABLE && spot.SupportedVehicleType == VehicleType.CAR)
            {
                count++;
                break;
            }
        }

        Assert.Equal(1, count);

        requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1239",
            VehicleType = "CAR"
        };
        responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.SUCCESS, responseDto.ResponseStatus);
        Assert.NotNull(responseDto.Ticket);

        parkingLot = _parkingLotRepository.GetParkingLotById(1);
        Assert.NotNull(parkingLot);
        parkingFloor = parkingLot!.ParkingFloors.First(floor => floor.Id == 3);
        count = 0;
        foreach (var spot in parkingFloor.Spots)
        {
            if (spot.Status == ParkingSpotStatus.AVAILABLE && spot.SupportedVehicleType == VehicleType.CAR)
            {
                count++;
                break;
            }
        }

        Assert.Equal(0, count);
    }

    [Fact]
    public void TestIssueWithWith1FloorUnderMaintenance()
    {
        InsertDummyData(3, new Dictionary<VehicleType, int> { { VehicleType.CAR, 1 } }, 1, 1, "Bangalore");
        var parkingLot = _parkingLotRepository.GetParkingLotById(1);
        Assert.NotNull(parkingLot);
        var parkingFloor = parkingLot!.ParkingFloors.First(floor => floor.Id == 2);
        parkingFloor.Status = FloorStatus.UNDER_MAINTENANCE;
        var requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1234",
            VehicleType = "CAR"
        };
        var responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.SUCCESS, responseDto.ResponseStatus);
        Assert.NotNull(responseDto.Ticket);

        requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1235",
            VehicleType = "CAR"
        };
        responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.SUCCESS, responseDto.ResponseStatus);
        Assert.NotNull(responseDto.Ticket);

        requestDto = new GenerateTicketRequestDto
        {
            GateId = 1,
            RegistrationNumber = "KA-01-HH-1235",
            VehicleType = "CAR"
        };
        responseDto = _ticketController.GenerateTicket(requestDto);
        Assert.Equal(ResponseStatus.FAILURE, responseDto.ResponseStatus);
        Assert.Null(responseDto.Ticket);
    }

    private void InsertDummyData(
        int numOfFloors,
        Dictionary<VehicleType, int> numOfSpotsPerVehicleTypePerFloor,
        int numOfEntryGates,
        int numOfExitGates,
        string address)
    {
        var parkingLot = SetupParkingLot(
            numOfFloors,
            numOfSpotsPerVehicleTypePerFloor,
            numOfEntryGates,
            numOfExitGates,
            address);
        _parkingLotRepository.Save(parkingLot);
        foreach (var gate in parkingLot.Gates)
        {
            _gateRepository.Save(gate);
        }
    }

    private ParkingLot.Models.ParkingLot SetupParkingLot(
        int numOfFloors,
        Dictionary<VehicleType, int> numOfSpotsPerVehicleTypePerFloor,
        int numOfEntryGates,
        int numOfExitGates,
        string address)
    {
        var parkingSpotId = 1;
        var parkingFloorId = 1;
        var parkingFloors = new List<ParkingFloor>();
        for (var i = 0; i < numOfFloors; i++)
        {
            var spots = new List<ParkingSpot>();
            foreach (var entry in numOfSpotsPerVehicleTypePerFloor)
            {
                for (var j = 0; j < entry.Value; j++)
                {
                    parkingSpotId++;
                    var parkingSpot = new ParkingSpot
                    {
                        Id = parkingSpotId,
                        SupportedVehicleType = entry.Key,
                        Status = ParkingSpotStatus.AVAILABLE,
                        Number = parkingSpotId
                    };
                    spots.Add(parkingSpot);
                }
            }

            var parkingFloor = new ParkingFloor
            {
                Id = parkingFloorId++,
                Spots = spots,
                FloorNumber = parkingFloorId - 1,
                Status = FloorStatus.OPERATIONAL
            };
            parkingFloors.Add(parkingFloor);
        }

        var gates = new List<Gate>();
        var parkingAttendantId = 1;
        for (var i = 0; i < numOfEntryGates; i++)
        {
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
            parkingAttendantId++;
        }

        for (var i = 0; i < numOfExitGates; i++)
        {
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
                Type = GateType.EXIT,
                ParkingAttendant = parkingAttendant
            };
            gates.Add(gate);
            parkingAttendantId++;
        }

        var parkingLot = new ParkingLot.Models.ParkingLot
        {
            Id = 1,
            ParkingFloors = parkingFloors,
            Gates = gates,
            Name = "Test Parking Lot",
            Address = address
        };
        return parkingLot;
    }
}
