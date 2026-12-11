using Smart_Building.Models;

namespace Smart_Building.Patterns.Behavioral.ChainOfResponsibility;

// أساس السلسلة: كل معالج يعرف مين اللي بعده
public abstract class AlertHandler
{
    private AlertHandler? _next;

    // بنربط المعالج ده بالمعالج اللي بعده، وبنرجّعه عشان نقدر نربط بسهولة
    public AlertHandler SetNext(AlertHandler next)
    {
        _next = next;
        return next;
    }

    // لو أنا أقدر أتعامل مع التنبيه: أتعامل معاه. لو لأ: أبعته للي بعدي
    public string Handle(Alert alert)
    {
        if (CanHandle(alert))
        {
            return Process(alert);
        }

        if (_next != null)
        {
            return _next.Handle(alert);
        }

        return "No handler available for this alert";
    }

    protected abstract bool CanHandle(Alert alert);
    protected abstract string Process(Alert alert);
}

// المشرف: يتعامل مع الخطورة البسيطة والمتوسطة
public class SupervisorHandler : AlertHandler
{
    protected override bool CanHandle(Alert alert)
    {
        return alert.Severity == "Low" || alert.Severity == "Medium";
    }

    protected override string Process(Alert alert)
    {
        return "Supervisor handled the alert: " + alert.Message;
    }
}

// المدير: يتعامل مع الخطورة العالية
public class ManagerHandler : AlertHandler
{
    protected override bool CanHandle(Alert alert)
    {
        return alert.Severity == "High";
    }

    protected override string Process(Alert alert)
    {
        return "Manager handled the alert: " + alert.Message;
    }
}