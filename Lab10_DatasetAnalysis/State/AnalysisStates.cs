namespace Lab10_ObserverState.State;

public sealed class ReadyState : IAnalysisState
{
    public string Name => "Ready";
    public void Start(AnalysisWorkflow workflow) => workflow.BeginProcessing();
}

public sealed class ProcessingState : IAnalysisState
{
    public string Name => "Processing";
    public void Start(AnalysisWorkflow workflow) => workflow.ExecuteAnalysis();
}

public sealed class CompletedState : IAnalysisState
{
    public string Name => "Completed";
    public void Start(AnalysisWorkflow workflow) => workflow.BeginProcessing();
}

public sealed class FailedState : IAnalysisState
{
    public string Name => "Failed";
    public void Start(AnalysisWorkflow workflow) => workflow.BeginProcessing();
}
