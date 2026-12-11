namespace Smart_Building.Patterns.Behavioral.State;

// حالة: الجهاز شغال
public class OnState : IDeviceState
{
    public string Name => "On";

    // لو شغال وجاله أمر تشغيل: يفضل شغال
    public IDeviceState On() => this;

    // لو شغال وجاله أمر إطفاء: يروح لحالة مطفي
    public IDeviceState Off() => new OffState();
}

// حالة: الجهاز مطفي
public class OffState : IDeviceState
{
    public string Name => "Off";

    // لو مطفي وجاله أمر تشغيل: يروح لحالة شغال
    public IDeviceState On() => new OnState();

    // لو مطفي وجاله أمر إطفاء: يفضل مطفي
    public IDeviceState Off() => this;
}

// حالة: الجهاز عطلان
public class FaultState : IDeviceState
{
    public string Name => "Fault";

    // الجهاز العطلان بيرفض أي أمر ويفضل عطلان
    public IDeviceState On() => this;
    public IDeviceState Off() => this;
}