namespace ParkingLot.Exceptions;

public class ParkingSpotNotAvailableException : Exception
{
    public ParkingSpotNotAvailableException(string message) : base(message)
    {
    }
}
