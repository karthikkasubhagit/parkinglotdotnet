namespace ParkingLot.Repositories;

public interface ParkingLotRepository
{
    Models.ParkingLot? GetParkingLotByGateId(long gateId);
    Models.ParkingLot? GetParkingLotById(long id);
    Models.ParkingLot Save(Models.ParkingLot parkingLot);
}
