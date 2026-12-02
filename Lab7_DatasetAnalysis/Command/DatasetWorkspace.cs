using DataLensPatterns.Core.Models;

namespace Lab7_CommandIterator.Command;

/// <summary>Получатель команд, хранящий текущее неизменяемое состояние набора.</summary>
public sealed class DatasetWorkspace
{
    public TabularDataset Current { get; private set; }
    public DatasetWorkspace(TabularDataset initial) => Current = initial ?? throw new ArgumentNullException(nameof(initial));
    public void Replace(TabularDataset dataset) => Current = dataset ?? throw new ArgumentNullException(nameof(dataset));
}
