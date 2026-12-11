using Smart_Building.Patterns.Creational;

namespace Smart_Building.Patterns.Structural.Adapter
{
    // Simulated SDK from another company (we cannot change it)
    public class VendorASdk
    {
        public bool IsPowered { get; private set; }

        public void PowerOn(int code)
        {
            IsPowered = true;
        }

        public void PowerOff(int code)
        {
            IsPowered = false;
        }
    }

    // Adapter: makes the vendor SDK look like our IDevice
    public class VendorAAdapter : IDevice
    {
        private const int PowerCode = 1234;
        private readonly VendorASdk _sdk;

        public string Name { get; }

        public string Status => _sdk.IsPowered ? "On" : "Off";

        public VendorAAdapter(string name, VendorASdk sdk)
        {
            Name = name;
            _sdk = sdk;
        }

        public void TurnOn() => _sdk.PowerOn(PowerCode);
        public void TurnOff() => _sdk.PowerOff(PowerCode);
    }
}