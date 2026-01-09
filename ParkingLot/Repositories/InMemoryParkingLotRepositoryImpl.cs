namespace ParkingLot.Repositories;

public class InMemoryParkingLotRepositoryImpl : ParkingLotRepository
{
    private readonly Dictionary<long, Models.ParkingLot> _parkingLotMap = new();
    private static long _id = 1;

    public Models.ParkingLot? GetParkingLotByGateId(long gateId)
    {
        return _parkingLotMap.Values.FirstOrDefault(parkingLot =>
            parkingLot.Gates.Any(gate => gate.Id == gateId));
    }

    public Models.ParkingLot? GetParkingLotById(long id)
    {
        _parkingLotMap.TryGetValue(id, out var parkingLot);
        return parkingLot;
    }

    public Models.ParkingLot Save(Models.ParkingLot parkingLot)
    {
        if (parkingLot.Id == 0)
        {
            parkingLot.Id = _id++;
        }

        _parkingLotMap[parkingLot.Id] = parkingLot;
        return parkingLot;
    }
}
