using ParkingLot.Models;

namespace ParkingLot.Repositories;

public class InMemoryGateRepositoryImpl : GateRepository
{
    private readonly Dictionary<long, Gate> _gateMap = new();
    private static long _id = 1;

    public Gate? FindById(long gateId)
    {
        _gateMap.TryGetValue(gateId, out var gate);
        return gate;
    }

    public Gate Save(Gate gate)
    {
        if (gate.Id == 0)
        {
            gate.Id = _id++;
        }

        _gateMap[gate.Id] = gate;
        return gate;
    }
}
