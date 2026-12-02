namespace Lab10_ObserverState.Observer;

public sealed record AnalysisEvent(string PreviousState, string CurrentState, string Message, DateTimeOffset OccurredAt);
public interface IAnalysisObserver { void Update(AnalysisEvent notification); }
