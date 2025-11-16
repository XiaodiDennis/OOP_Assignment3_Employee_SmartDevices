namespace SmartDevicesExercise.Devices;

public sealed class SmartPhone : ISmartDevice
{
    public string DeviceName { get; set; }
    public int BatteryLevel { get; set; }

    private bool _isOn;

    public SmartPhone(string deviceName, int batteryLevel)
    {
        DeviceName = deviceName;
        BatteryLevel = batteryLevel;
        _isOn = false;
    }

    public void TurnOn()
    {
        _isOn = true;
        Console.WriteLine($"{DeviceName} is now ON.");
    }

    public void TurnOff()
    {
        _isOn = false;
        Console.WriteLine($"{DeviceName} is now OFF.");
    }

    public void ShowStatus()
    {
        var powerStatus = _isOn ? "ON" : "OFF";
        Console.WriteLine($"Device: {DeviceName} | Battery: {BatteryLevel}% | Status: {powerStatus}");
    }

    public void MakeCall(string contactName)
    {
        if (_isOn)
        {
            Console.WriteLine($"Calling {contactName} from {DeviceName}...");
        }
        else
        {
            Console.WriteLine($"{DeviceName} is OFF. Please turn it on before making a call.");
        }
    }
}
