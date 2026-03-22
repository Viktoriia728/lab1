using AirplaneLibrary;

class Program
{
    static void Main()
    {
        CargoPlane cargo = new CargoPlane(
            "Boeing 747", 500, "FR123",
            68, "FedEx",
            12000, 900,
            20000
        );

        PassengerPlane passenger = new PassengerPlane(
            "Airbus A320", 600, "PS456",
            35, "WizzAir",
            11000, 850,
            180
        );

        cargo.ChangeSpeed(100);
        passenger.ChangeSpeed(-50);

        Console.WriteLine("=== ТРАНСПОРТНИЙ ЛІТАК ===");
        Console.WriteLine(cargo.GetInfo());

        Console.WriteLine("\n=== ПАСАЖИРСЬКИЙ ЛІТАК ===");
        Console.WriteLine(passenger.GetInfo());
    }
}