namespace ParkingLot.Exceptions;

public class InvalidGateException : Exception
{
    public InvalidGateException(string message) : base(message)
    {
    }
}
