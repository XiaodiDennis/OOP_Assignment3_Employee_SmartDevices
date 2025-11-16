namespace SmartDevicesExercise;

using SmartDevicesExercise.Devices;

internal static class Program
{
    private static void Main()
    {
        List<ISmartDevice> devices =
        [
            new SmartPhone(deviceName: "Samsung Galaxy", batteryLevel: 85),
            new SmartWatch(deviceName: "Apple Watch", batteryLevel: 60)
        ];

        foreach (var device in devices)
        {
            device.TurnOn();
            device.ShowStatus();
            Console.WriteLine();
        }

        if (devices.FirstOrDefault() is SmartPhone phone)
        {
            phone.MakeCall("Alice");
        }

        if (devices.Skip(1).FirstOrDefault() is SmartWatch watch)
        {
            watch.TrackSteps(5000);
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
