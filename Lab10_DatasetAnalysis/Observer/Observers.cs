namespace Lab10_ObserverState.Observer;

public sealed class ConsoleAnalysisObserver : IAnalysisObserver
{
    public void Update(AnalysisEvent notification) =>
        Console.WriteLine($"[Observer] {notification.PreviousState} -> {notification.CurrentState}: {notification.Message}");
}

public sealed class AnalysisStatisticsObserver : IAnalysisObserver
{
    public int TransitionCount { get; private set; }
    public int CompletedCount { get; private set; }
    public void Update(AnalysisEvent notification)
    {
        TransitionCount++;
        if (notification.CurrentState == "Completed") CompletedCount++;
    }
}
