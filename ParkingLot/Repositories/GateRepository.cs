using ParkingLot.Models;

namespace ParkingLot.Repositories;

public interface GateRepository
{
    Gate? FindById(long gateId);
    Gate Save(Gate gate);
}
