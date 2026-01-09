namespace ParkingLot.Exceptions;

public class InvalidParkingLotException : Exception
{
    public InvalidParkingLotException(string message) : base(message)
    {
    }
}
