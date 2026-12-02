namespace Lab7_CommandIterator.Command;

/// <summary>Инициатор команд: хранит стек выполненных операций и поддерживает отмену.</summary>
public sealed class CommandInvoker
{
    private readonly Stack<ICommand> _history = new();
    public void Execute(ICommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        command.Execute();
        _history.Push(command);
        Console.WriteLine($"[Command] Выполнено: {command.Name}");
    }
    public bool Undo()
    {
        if (_history.Count == 0) return false;
        var command = _history.Pop();
        command.Undo();
        Console.WriteLine($"[Command] Отменено: {command.Name}");
        return true;
    }
    public int HistoryCount => _history.Count;
}
