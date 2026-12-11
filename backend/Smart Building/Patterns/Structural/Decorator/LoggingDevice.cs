using Smart_Building.Patterns.Creational;

namespace Smart_Building.Patterns.Structural.Decorator
{
    // Base decorator: wraps another device and forwards every call to it
    public abstract class DeviceDecorator : IDevice
    {
        protected readonly IDevice _inner;

        protected DeviceDecorator(IDevice inner)
        {
            _inner = inner;
        }

        public virtual string Name => _inner.Name;
        public virtual string Status => _inner.Status;

        public virtual void TurnOn() => _inner.TurnOn();
        public virtual void TurnOff() => _inner.TurnOff();
    }

    // Adds logging on top of any device
    public class LoggingDevice : DeviceDecorator
    {
        public LoggingDevice(IDevice inner) : base(inner)
        {
        }

        public override void TurnOn()
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {Name}: turning ON");
            base.TurnOn();
        }

        public override void TurnOff()
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {Name}: turning OFF");
            base.TurnOff();
        }
    }
}