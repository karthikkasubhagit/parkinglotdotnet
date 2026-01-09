using ParkingLot.Models;

namespace ParkingLot.Repositories;

public interface VehicleRepository
{
    Vehicle? GetVehicleByRegistrationNumber(string registrationNumber);
    Vehicle Save(Vehicle vehicle);
}
