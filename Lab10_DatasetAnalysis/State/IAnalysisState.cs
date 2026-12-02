namespace Lab10_ObserverState.State;

public interface IAnalysisState
{
    string Name { get; }
    void Start(AnalysisWorkflow workflow);
}
