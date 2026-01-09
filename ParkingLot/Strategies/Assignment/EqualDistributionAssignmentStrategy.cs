using ParkingLot.Models;

namespace ParkingLot.Strategies.Assignment;

public class EqualDistributionAssignmentStrategy : SpotAssignmentStrategy
{
    public ParkingSpot? AssignSpot(ParkingLot.Models.ParkingLot parkingLot, VehicleType vehicleType)
    {
        var floorWiseDistribution = new Dictionary<long, int>();
        foreach (var parkingFloor in parkingLot.ParkingFloors)
        {
            if (parkingFloor.Status == FloorStatus.OPERATIONAL)
            {
                foreach (var spot in parkingFloor.Spots)
                {
                    if (spot.Status == ParkingSpotStatus.AVAILABLE && spot.SupportedVehicleType == vehicleType)
                    {
                        floorWiseDistribution[parkingFloor.Id] =
                            floorWiseDistribution.GetValueOrDefault(parkingFloor.Id, 0) + 1;
                    }
                }
            }
        }

        long maxFloorId = -1;
        var maxSpots = int.MinValue;
        foreach (var entry in floorWiseDistribution)
        {
            if (entry.Value > maxSpots)
            {
                maxSpots = entry.Value;
                maxFloorId = entry.Key;
            }
        }

        var parkingFloorMatch = parkingLot.ParkingFloors.FirstOrDefault(floor => floor.Id == maxFloorId);
        if (parkingFloorMatch == null)
        {
            return null;
        }

        foreach (var spot in parkingFloorMatch.Spots)
        {
            if (spot.Status == ParkingSpotStatus.AVAILABLE && spot.SupportedVehicleType == vehicleType)
            {
                spot.Status = ParkingSpotStatus.OCCUPIED;
                return spot;
            }
        }

        return null;
    }
}
