namespace Smart_Building.Patterns.Creational
{
    // Factory: creates the right device from its type name
    public class DeviceFactory
    {
        public IDevice Create(string type, string name)
        {
            return type?.Trim().ToLowerInvariant() switch
            {
                "light" => new LightDevice(name),
                "ac" => new AcDevice(name),
                "sensor" => new SensorDevice(name),
                _ => throw new ArgumentException($"Unknown device type: {type}")
            };
        }
    }

    // Light device
    public class LightDevice : IDevice
    {
        public string Name { get; }
        public string Status { get; private set; } = "Off";

        public LightDevice(string name)
        {
            Name = name;
        }

        public void TurnOn() => Status = "On";
        public void TurnOff() => Status = "Off";
    }

    // Air conditioner device
    public class AcDevice : IDevice
    {
        public string Name { get; }
        public string Status { get; private set; } = "Off";
        public int Temperature { get; private set; } = 24;

        public AcDevice(string name)
        {
            Name = name;
        }

        public void TurnOn() => Status = "On";
        public void TurnOff() => Status = "Off";

        public void SetTemp(int temperature)
        {
            Temperature = temperature;
        }
    }

    // Sensor device (reads values, always "On" once started)
    public class SensorDevice : IDevice
    {
        public string Name { get; }
        public string Status { get; private set; } = "Off";

        public SensorDevice(string name)
        {
            Name = name;
        }

        public void TurnOn() => Status = "On";
        public void TurnOff() => Status = "Off";

        public double Read()
        {
            return Status == "On" ? Random.Shared.NextDouble() * 100 : 0;
        }
    }
}