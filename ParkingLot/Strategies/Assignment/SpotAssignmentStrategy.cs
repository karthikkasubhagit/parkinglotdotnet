using ParkingLot.Models;

namespace ParkingLot.Strategies.Assignment;

public interface SpotAssignmentStrategy
{
    ParkingSpot? AssignSpot(ParkingLot.Models.ParkingLot parkingLot, VehicleType vehicleType);
}
