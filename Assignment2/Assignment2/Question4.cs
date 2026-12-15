namespace Assignment2;

public class Vehicle
{
    public string Vin { get; set; }
    public string Model { get; set; }
    protected string CurrentCoordinates { get; set; }
    private readonly string _telemetryEncryptionKey;

    public Vehicle(string vin, string model)
    {
        Vin = vin;
        Model = model;
        CurrentCoordinates = "0.0000 N, 0.0000 E";
        _telemetryEncryptionKey = Guid.NewGuid().ToString("N")[..8];
    }

    public void LogGPS(double latitude, double longitude)
    {
        CurrentCoordinates = $"{latitude:F4} N, {longitude:F4} E";
        Console.WriteLine($"[Vehicle GPS] VIN {Vin} coordinates logged: {CurrentCoordinates}");
    }

    protected string GetEncryptionToken() => _telemetryEncryptionKey;
}

public class MotorizedVehicle : Vehicle
{
    public int Horsepower { get; set; }
    protected double FuelOrChargePercent { get; set; }

    public MotorizedVehicle(string vin, string model, int horsepower, double fuelOrChargePercent)
        : base(vin, model)
    {
        Horsepower = horsepower;
        FuelOrChargePercent = fuelOrChargePercent;
    }

    public virtual void StartEngine()
    {
        Console.WriteLine($"[MotorizedVehicle] Starting engine for {Model} with {Horsepower} HP.");
    }

    public virtual double CalculateRange()
    {
        return FuelOrChargePercent * 5.0;
    }
}

public class ElectricTruck : MotorizedVehicle
{
    public double BatteryCapacityKWh { get; set; }
    public double CargoTons { get; set; }

    public ElectricTruck(string vin, string model, int horsepower, double batteryCapacityKWh, double cargoTons, double initialCharge)
        : base(vin, model, horsepower, initialCharge)
    {
        BatteryCapacityKWh = batteryCapacityKWh;
        CargoTons = cargoTons;
    }

    public override void StartEngine()
    {
        Console.WriteLine($"[ElectricTruck] Initializing electric inverter and high-voltage bus for {Model} (Silent Start).");
    }

    public override double CalculateRange()
    {
        double effectiveKWh = BatteryCapacityKWh * (FuelOrChargePercent / 100.0);
        double consumptionPerMile = 1.8 + (CargoTons * 0.15);
        return effectiveKWh / consumptionPerMile;
    }

    public void DisplayFleetStatus()
    {
        Console.WriteLine($"--- Fleet Status: {Model} (VIN: {Vin}) ---");
        Console.WriteLine($"Location (Protected Base Member): {CurrentCoordinates}");
        Console.WriteLine($"Power: {Horsepower} HP | Battery: {BatteryCapacityKWh} kWh ({FuelOrChargePercent}% charge)");
        Console.WriteLine($"Cargo: {CargoTons} tons | Estimated Range: {CalculateRange():F1} miles");
        Console.WriteLine($"Telemetry Token (Protected Accessor): {GetEncryptionToken()}");
    }
}

public static class Question4
{
    public static void Run()
    {
        Console.WriteLine("=== Question 4: Multilevel Inheritance - Vehicle Telematics ===");

        var truck = new ElectricTruck("1FTFW1ED8NFA00123", "Tesla Semi", 1020, 900.0, 18.5, 88.0);

        truck.LogGPS(37.7749, -122.4194);
        truck.StartEngine();
        truck.DisplayFleetStatus();

        Console.WriteLine();
    }
}
