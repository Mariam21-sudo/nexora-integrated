namespace Smart_Building.Patterns.Behavioral.State;

public interface IDeviceState
{
    string Name { get; }
    IDeviceState On();
    IDeviceState Off();
}