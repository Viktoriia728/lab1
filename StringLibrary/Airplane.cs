namespace AirplaneLibrary;

public class Airplane
{
    public string Type { get; set; }
    public double CurrentSpeed { get; private set; }
    public string CurrentFlight { get; set; }
    public double WingSpan { get; set; }
    public string Company { get; set; }
    public double MaxAltitude { get; set; }
    public double MaxSpeed { get; set; }

    // Конструктор
    public Airplane(string type, double currentSpeed, string currentFlight,
                    double wingSpan, string company,
                    double maxAltitude, double maxSpeed)
    {
        Type = type;
        CurrentSpeed = currentSpeed;
        CurrentFlight = currentFlight;
        WingSpan = wingSpan;
        Company = company;
        MaxAltitude = maxAltitude;
        MaxSpeed = maxSpeed;
    }

    // Зміна швидкості
    public void ChangeSpeed(double delta)
    {
        CurrentSpeed += delta;

        if (CurrentSpeed < 0)
            CurrentSpeed = 0;

        if (CurrentSpeed > MaxSpeed)
            CurrentSpeed = MaxSpeed;
    }

    // Отримання швидкості
    public double GetSpeed()
    {
        return CurrentSpeed;
    }

    // Інформація
    public virtual string GetInfo()
    {
        return $"Тип: {Type}\n" +
               $"Швидкість: {CurrentSpeed} км/год\n" +
               $"Рейс: {CurrentFlight}\n" +
               $"Розмах крила: {WingSpan} м\n" +
               $"Компанія: {Company}\n" +
               $"Макс висота: {MaxAltitude} м\n" +
               $"Макс швидкість: {MaxSpeed} км/год";
    }
}