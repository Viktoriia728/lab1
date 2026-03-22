namespace AirplaneLibrary;

public class CargoPlane : Airplane
{
    public double LoadCapacity { get; set; } 

    public CargoPlane(string type, double currentSpeed, string currentFlight,
                      double wingSpan, string company,
                      double maxAltitude, double maxSpeed,
                      double loadCapacity)
        : base(type, currentSpeed, currentFlight,
               wingSpan, company, maxAltitude, maxSpeed)
    {
        LoadCapacity = loadCapacity;
    }

    public override string GetInfo()
    {
        return base.GetInfo() +
               $"\nВантажопідйомність: {LoadCapacity} кг";
    }
}