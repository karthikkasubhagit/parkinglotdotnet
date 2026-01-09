using ParkingLot.Models;

namespace ParkingLot.Strategies.Assignment;

public class AssignNearestAvailableSpotStrategy : SpotAssignmentStrategy
{
    public ParkingSpot? AssignSpot(ParkingLot.Models.ParkingLot parkingLot, VehicleType vehicleType)
    {
        foreach (var parkingFloor in parkingLot.ParkingFloors)
        {
            if (parkingFloor.Status == FloorStatus.OPERATIONAL)
            {
                foreach (var spot in parkingFloor.Spots)
                {
                    if (spot.Status == ParkingSpotStatus.AVAILABLE && spot.SupportedVehicleType == vehicleType)
                    {
                        spot.Status = ParkingSpotStatus.OCCUPIED;
                        return spot;
                    }
                }
            }
        }

        return null;
    }
}
