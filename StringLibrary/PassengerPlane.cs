namespace AirplaneLibrary;

public class PassengerPlane : Airplane
{
    public int PassengerCount { get; set; }

    public PassengerPlane(string type, double currentSpeed, string currentFlight,
                          double wingSpan, string company,
                          double maxAltitude, double maxSpeed,
                          int passengerCount)
        : base(type, currentSpeed, currentFlight,
               wingSpan, company, maxAltitude, maxSpeed)
    {
        PassengerCount = passengerCount;
    }

    public override string GetInfo()
    {
        return base.GetInfo() +
               $"\nКількість пасажирів: {PassengerCount}";
    }
}