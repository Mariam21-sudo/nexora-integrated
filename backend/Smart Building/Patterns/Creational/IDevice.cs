namespace Smart_Building.Patterns.Creational
{
    // The "contract" every device must follow
    public interface IDevice
    {
        string Name { get; }
        string Status { get; }

        void TurnOn();
        void TurnOff();
    }
}