using Smart_Building.Models;

namespace Smart_Building.Patterns.Behavioral.Observer;

// أي حد عايز يتبلّغ بقراءة جديدة لازم يعمل الميثود دي
public interface IObserver
{
    void Update(DeviceReading reading);
}

// محطة استقبال القراءات: بتبلّغ كل المشتركين
public class SensorHub
{
    // قائمة المشتركين
    private readonly List<IObserver> _observers = new();

    // اشتراك جديد
    public void Attach(IObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    // إلغاء اشتراك
    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }

    // بلّغ كل المشتركين بقراءة جديدة
    public void Notify(DeviceReading reading)
    {
        foreach (IObserver observer in _observers.ToList())
        {
            observer.Update(reading);
        }
    }
}