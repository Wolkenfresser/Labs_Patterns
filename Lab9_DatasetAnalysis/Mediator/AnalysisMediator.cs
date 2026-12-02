using DataLensPatterns.Core.Models;
using Lab9_MediatorMemento.Memento;

namespace Lab9_MediatorMemento.Mediator;

/// <summary>Посредник устраняет прямые связи между панелями и координирует сеанс анализа.</summary>
public sealed class AnalysisMediator
{
    private readonly AnalysisSession _session;
    private readonly Stack<DatasetMemento> _undo = new();
    private SummaryPanel? _summaryPanel;
    private ActivityPanel? _activityPanel;
    public AnalysisMediator(AnalysisSession session) => _session = session;
    public void Register(SummaryPanel panel) => _summaryPanel = panel;
    public void Register(ActivityPanel panel) => _activityPanel = panel;

    public void ApplyFilter(NumericFilter filter)
    {
        _undo.Push(_session.CreateMemento("До фильтра " + filter.ColumnName));
        _session.ApplyFilter(filter);
        Publish("Применён фильтр " + filter.ColumnName + $" [{filter.Minimum}; {filter.Maximum}].");
    }

    public bool Undo()
    {
        if (_undo.Count == 0) return false;
        var snapshot = _undo.Pop();
        _session.Restore(snapshot);
        Publish("Восстановлен снимок: " + snapshot.Description + ".");
        return true;
    }

    private void Publish(string message)
    {
        _summaryPanel?.Refresh(_session.CreateReport());
        _activityPanel?.Add(message);
    }
}
