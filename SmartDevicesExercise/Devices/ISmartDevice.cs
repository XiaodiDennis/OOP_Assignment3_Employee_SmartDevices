namespace SmartDevicesExercise.Devices;

public interface ISmartDevice
{
    string DeviceName { get; set; }
    int BatteryLevel { get; set; }

    void TurnOn();
    void TurnOff();
    void ShowStatus();
}
