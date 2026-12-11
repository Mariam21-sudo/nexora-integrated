using Smart_Building.Patterns.Creational;

namespace Smart_Building.Patterns.Structural.Composite
{
    // Common contract for a single device and a group of devices
    public interface IBuildingNode
    {
        string Name { get; }
        void TurnOffAll();
        double TotalPower();
    }

    // Leaf: one single device
    public class DeviceLeaf : IBuildingNode
    {
        private readonly IDevice _device;
        private readonly double _powerWatts;

        public string Name => _device.Name;

        public DeviceLeaf(IDevice device, double powerWatts)
        {
            _device = device;
            _powerWatts = powerWatts;
        }

        public void TurnOffAll() => _device.TurnOff();

        // A device uses power only while it is On
        public double TotalPower() => _device.Status == "On" ? _powerWatts : 0;
    }

    // Composite: a group (room / floor) that holds other nodes
    public class RoomGroup : IBuildingNode
    {
        private readonly List<IBuildingNode> _children = new();

        public string Name { get; }

        public RoomGroup(string name)
        {
            Name = name;
        }

        public void Add(IBuildingNode node) => _children.Add(node);

        public void Remove(IBuildingNode node) => _children.Remove(node);

        public void TurnOffAll()
        {
            foreach (var child in _children)
                child.TurnOffAll();
        }

        public double TotalPower() => _children.Sum(c => c.TotalPower());
    }
}