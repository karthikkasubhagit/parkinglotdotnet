using ParkingLot.Models;

namespace ParkingLot.Repositories;

public class InMemoryVehicleRepositoryImpl : VehicleRepository
{
    private readonly Dictionary<long, Vehicle> _vehicleMap = new();
    private static long _id = 0;

    public Vehicle? GetVehicleByRegistrationNumber(string registrationNumber)
    {
        return _vehicleMap.Values.FirstOrDefault(vehicle => vehicle.RegistrationNumber == registrationNumber);
    }

    public Vehicle Save(Vehicle vehicle)
    {
        if (vehicle.Id == 0)
        {
            vehicle.Id = _id++;
        }

        _vehicleMap[vehicle.Id] = vehicle;
        return vehicle;
    }
}
