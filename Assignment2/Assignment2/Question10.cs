namespace Assignment2;

public interface ISensorReadable
{
    void ReadSensors();
    Dictionary<string, double> GetTelemetry();
}

public interface INavigable
{
    void NavigateTo(double x, double y);
    void StopNavigation();
}

public interface IChargeable
{
    void DockAtCharger();
    int BatteryPercentage { get; }
}

public abstract class BaseRobot
{
    public string RobotId { get; }
    public string FirmwareVersion { get; }
    public bool IsOperational { get; protected set; }

    protected BaseRobot(string robotId, string firmwareVersion)
    {
        RobotId = robotId;
        FirmwareVersion = firmwareVersion;
        IsOperational = false;
    }

    public abstract void BootSequence();
    public abstract void Shutdown();

    public void PerformCoreDiagnostics()
    {
        Console.WriteLine($"[Core BaseRobot Diagnostics] ID: {RobotId} | Firmware: v{FirmwareVersion} | State: {(IsOperational ? "Online" : "Offline")}");
    }
}

public class WarehouseRobot : BaseRobot, ISensorReadable, INavigable, IChargeable
{
    private double _posX;
    private double _posY;
    private int _battery;
    private readonly Dictionary<string, double> _sensorData = [];

    public int BatteryPercentage => _battery;

    public WarehouseRobot(string robotId, string firmwareVersion, int initialBattery)
        : base(robotId, firmwareVersion)
    {
        _battery = initialBattery;
        _posX = 0.0;
        _posY = 0.0;
    }

    public override void BootSequence()
    {
        IsOperational = true;
        Console.WriteLine($"[WarehouseRobot {RobotId}] Initializing hardware buses, LIDAR spinning up, RTOS loaded.");
    }

    public override void Shutdown()
    {
        StopNavigation();
        IsOperational = false;
        Console.WriteLine($"[WarehouseRobot {RobotId}] Shutting down motor controllers and powering down sensors.");
    }

    public void ReadSensors()
    {
        _sensorData["LidarDistanceMeters"] = 4.35;
        _sensorData["UltrasonicFrontCm"] = 42.0;
        _sensorData["ThermalTempC"] = 38.2;

        Console.WriteLine($"[WarehouseRobot {RobotId}] Sensors sampled. Telemetry updated.");
    }

    public Dictionary<string, double> GetTelemetry() => new(_sensorData);

    public void NavigateTo(double x, double y)
    {
        if (!IsOperational)
        {
            Console.WriteLine($"[WarehouseRobot {RobotId}] Error: Cannot navigate while offline.");
            return;
        }

        _posX = x;
        _posY = y;
        _battery = Math.Max(0, _battery - 8);
        Console.WriteLine($"[WarehouseRobot {RobotId}] Navigated to waypoint ({_posX:F1}, {_posY:F1}). Battery level: {_battery}%.");
    }

    public void StopNavigation()
    {
        Console.WriteLine($"[WarehouseRobot {RobotId}] Emergency/Waypoint brake engaged. Position fixed at ({_posX:F1}, {_posY:F1}).");
    }

    public void DockAtCharger()
    {
        StopNavigation();
        Console.WriteLine($"[WarehouseRobot {RobotId}] Docked into autonomous induction charging cradle.");
        _battery = 100;
        Console.WriteLine($"[WarehouseRobot {RobotId}] Recharged to {_battery}%.");
    }
}

public static class Question10
{
    public static void Run()
    {
        Console.WriteLine("=== Question 10: Abstract Class vs Interface - Robot Engine ===");

        Console.WriteLine("Architectural Note: C# forbids multiple class inheritance to prevent the Diamond Problem");
        Console.WriteLine("(ambiguous memory layouts and duplicate conflicting state). Interfaces define capability");
        Console.WriteLine("contracts without holding instance state, enabling safe multiple implementation.\n");

        var robot = new WarehouseRobot("ROBO-WH-702", "3.4.1", 45);

        robot.BootSequence();
        robot.PerformCoreDiagnostics();

        ISensorReadable sensorUnit = robot;
        sensorUnit.ReadSensors();
        foreach (var (metric, val) in sensorUnit.GetTelemetry())
        {
            Console.WriteLine($"  Telemetry -> {metric}: {val}");
        }

        INavigable navUnit = robot;
        navUnit.NavigateTo(14.5, 28.0);

        IChargeable chargeUnit = robot;
        Console.WriteLine($"Battery check via IChargeable: {chargeUnit.BatteryPercentage}%");
        chargeUnit.DockAtCharger();

        robot.Shutdown();
        Console.WriteLine();
    }
}
