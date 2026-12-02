using DataLensPatterns.Core.Models;
using DataLensPatterns.Core.Services;
using Lab10_ObserverState.Observer;

namespace Lab10_ObserverState.State;

/// <summary>Контекст State; публикует переходы наблюдателям и делегирует запуск текущему состоянию.</summary>
public sealed class AnalysisWorkflow
{
    private readonly DatasetAnalyzer _analyzer = new();
    private readonly List<IAnalysisObserver> _observers = new();
    private IAnalysisState _state = new ReadyState();
    public TabularDataset Dataset { get; }
    public AnalysisReport? LastReport { get; private set; }
    public string StateName => _state.Name;

    public AnalysisWorkflow(TabularDataset dataset) => Dataset = dataset ?? throw new ArgumentNullException(nameof(dataset));
    public void Subscribe(IAnalysisObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer)) _observers.Add(observer);
    }
    public void Unsubscribe(IAnalysisObserver observer) => _observers.Remove(observer);
    public AnalysisReport? Run()
    {
        _state.Start(this);
        return LastReport;
    }
    internal void BeginProcessing()
    {
        TransitionTo(new ProcessingState(), "Запущена обработка набора данных.");
        _state.Start(this);
    }
    internal void ExecuteAnalysis()
    {
        try
        {
            LastReport = _analyzer.Analyze(Dataset);
            TransitionTo(new CompletedState(), $"Анализ завершён: {LastReport.RowCount} строк, заполненность {LastReport.CompletenessPercent:F2}%.");
        }
        catch (Exception exception)
        {
            LastReport = null;
            TransitionTo(new FailedState(), "Ошибка анализа: " + exception.Message);
        }
    }
    private void TransitionTo(IAnalysisState next, string message)
    {
        var previous = _state.Name;
        _state = next;
        var notification = new AnalysisEvent(previous, _state.Name, message, DateTimeOffset.Now);
        foreach (var observer in _observers.ToArray()) observer.Update(notification);
    }
}
