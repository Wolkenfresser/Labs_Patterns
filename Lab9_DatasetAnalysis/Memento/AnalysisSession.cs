using DataLensPatterns.Core.Models;
using DataLensPatterns.Core.Services;

namespace Lab9_MediatorMemento.Memento;

/// <summary>Создатель снимков: сохраняет и восстанавливает неизменяемое состояние набора.</summary>
public sealed class AnalysisSession
{
    private readonly Guid _ownerId = Guid.NewGuid();
    private readonly DatasetAnalyzer _analyzer = new();
    public TabularDataset Dataset { get; private set; }
    public AnalysisSession(TabularDataset dataset) => Dataset = dataset ?? throw new ArgumentNullException(nameof(dataset));
    public AnalysisReport CreateReport() => _analyzer.Analyze(Dataset);
    public DatasetMemento CreateMemento(string description) => new(_ownerId, Dataset, description);
    public void ApplyFilter(NumericFilter filter) => Dataset = _analyzer.FilterNumeric(Dataset, filter);
    public void Restore(DatasetMemento memento)
    {
        ArgumentNullException.ThrowIfNull(memento);
        if (memento.OwnerId != _ownerId) throw new InvalidOperationException("Снимок создан другим сеансом анализа.");
        Dataset = memento.SavedDataset;
    }
}
