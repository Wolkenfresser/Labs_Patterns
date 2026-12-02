using DataLensPatterns.Core.Models;

namespace Lab9_MediatorMemento.Mediator;

/// <summary>Коллега: публикует запрос посреднику, не обращаясь к другим панелям.</summary>
public sealed class FilterPanel
{
    private readonly AnalysisMediator _mediator;
    public FilterPanel(AnalysisMediator mediator) => _mediator = mediator;
    public void Submit(NumericFilter filter) => _mediator.ApplyFilter(filter);
}

public sealed class SummaryPanel
{
    public AnalysisReport? LastReport { get; private set; }
    public void Refresh(AnalysisReport report)
    {
        LastReport = report;
        Console.WriteLine($"[SummaryPanel] {report.RowCount} строк; заполненность {report.CompletenessPercent:F2}%.");
    }
}

public sealed class ActivityPanel
{
    private readonly List<string> _messages = new();
    public void Add(string message)
    {
        _messages.Add(message);
        Console.WriteLine("[ActivityPanel] " + message);
    }
    public IReadOnlyList<string> Messages => _messages.AsReadOnly();
}
