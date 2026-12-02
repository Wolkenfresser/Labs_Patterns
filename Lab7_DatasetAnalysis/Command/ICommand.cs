namespace Lab7_CommandIterator.Command;

public interface ICommand
{
    string Name { get; }
    void Execute();
    void Undo();
}
