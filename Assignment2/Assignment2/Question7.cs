namespace Assignment2;

public abstract class SmartDevice
{
    public string DeviceId { get; }
    public string DeviceName { get; }
    public bool IsPoweredOn { get; protected set; }

    protected SmartDevice(string deviceId, string deviceName)
    {
        DeviceId = deviceId;
        DeviceName = deviceName;
        IsPoweredOn = false;
    }

    public abstract void TurnOn();
    public abstract void TurnOff();
    public abstract double GetEnergyConsumption();
}

public class SmartLight : SmartDevice
{
    public int BrightnessPercentage { get; set; } = 100;
    public string ColorHex { get; set; } = "#FFFFFF";

    public SmartLight(string deviceId, string deviceName) : base(deviceId, deviceName)
    {
    }

    public override void TurnOn()
    {
        IsPoweredOn = true;
        Console.WriteLine($"[SmartLight: {DeviceName}] Zigbee Command: CLUSTER_ON_OFF::SET_ON | Brightness: {BrightnessPercentage}% | Color: {ColorHex}");
    }

    public override void TurnOff()
    {
        IsPoweredOn = false;
        Console.WriteLine($"[SmartLight: {DeviceName}] Zigbee Command: CLUSTER_ON_OFF::SET_OFF");
    }

    public override double GetEnergyConsumption()
    {
        return IsPoweredOn ? 0.012 * (BrightnessPercentage / 100.0) : 0.001;
    }
}

public class SmartThermostat : SmartDevice
{
    public double TargetTemperatureC { get; set; } = 22.0;

    public SmartThermostat(string deviceId, string deviceName) : base(deviceId, deviceName)
    {
    }

    public override void TurnOn()
    {
        IsPoweredOn = true;
        Console.WriteLine($"[SmartThermostat: {DeviceName}] Z-Wave Command: THERMOSTAT_MODE_SET (Target: {TargetTemperatureC}°C)");
    }

    public override void TurnOff()
    {
        IsPoweredOn = false;
        Console.WriteLine($"[SmartThermostat: {DeviceName}] Z-Wave Command: THERMOSTAT_MODE_OFF (Standby mode)");
    }

    public override double GetEnergyConsumption()
    {
        return IsPoweredOn ? 0.085 : 0.005;
    }
}

public class SmartAC : SmartDevice
{
    public int CoolingPowerKw { get; set; } = 2;

    public SmartAC(string deviceId, string deviceName) : base(deviceId, deviceName)
    {
    }

    public override void TurnOn()
    {
        IsPoweredOn = true;
        Console.WriteLine($"[SmartAC: {DeviceName}] MQTT Publish: topic='home/hvac/power', payload='RUN_COMPRESSOR_STAGE_1'");
    }

    public override void TurnOff()
    {
        IsPoweredOn = false;
        Console.WriteLine($"[SmartAC: {DeviceName}] MQTT Publish: topic='home/hvac/power', payload='SHUTDOWN_COMPRESSOR'");
    }

    public override double GetEnergyConsumption()
    {
        return IsPoweredOn ? CoolingPowerKw * 1.35 : 0.008;
    }
}

public class SmartHomeController
{
    private readonly List<SmartDevice> _devices = [];

    public void RegisterDevice(SmartDevice device)
    {
        _devices.Add(device);
    }

    public void ActivateEcoMode()
    {
        Console.WriteLine("\n[Hub Central Loop] Activating Eco-Mode across registered devices:");
        foreach (var device in _devices)
        {
            device.TurnOn();
        }
    }

    public void ShowTelemetry()
    {
        Console.WriteLine("\n[Hub Telemetry] Polling energy consumption:");
        double totalPower = 0;
        foreach (var device in _devices)
        {
            double power = device.GetEnergyConsumption();
            totalPower += power;
            Console.WriteLine($"  - {device.DeviceName} ({device.DeviceId}) Status: {(device.IsPoweredOn ? "ON" : "OFF")}, Load: {power:F3} kWh");
        }
        Console.WriteLine($"Total System Energy Draw: {totalPower:F3} kWh");
    }
}

public static class Question7
{
    public static void Run()
    {
        Console.WriteLine("=== Question 7: Abstraction - Smart Home Automation Framework ===");

        var hub = new SmartHomeController();
        hub.RegisterDevice(new SmartLight("LGT-01", "Living Room Chandelier"));
        hub.RegisterDevice(new SmartThermostat("THM-01", "Hallway Thermostat"));
        hub.RegisterDevice(new SmartAC("AC-01", "Master Bedroom AC"));

        hub.ActivateEcoMode();
        hub.ShowTelemetry();

        Console.WriteLine();
    }
}
