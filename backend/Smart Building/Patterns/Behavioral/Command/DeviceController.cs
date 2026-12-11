namespace Smart_Building.Patterns.Behavioral.Command;

// بينفّذ الأوامر ويفتكرها، عشان نقدر نرجّع آخر أمر
public class DeviceController
{
    // Stack = كومة: آخر أمر دخل هو أول أمر يطلع (زي كوباية فوق كوباية)
    private readonly Stack<ICommand> _history = new();

    // ينفّذ الأمر ويحفظه في السجل
    public void Execute(ICommand command)
    {
        command.Execute();
        _history.Push(command);
    }

    // يرجّع آخر أمر اتنفّذ. بيرجّع true لو رجّع حاجة، و false لو مفيش أوامر
    public bool UndoLast()
    {
        if (_history.Count == 0)
        {
            return false;
        }

        ICommand last = _history.Pop();
        last.Undo();
        return true;
    }
}