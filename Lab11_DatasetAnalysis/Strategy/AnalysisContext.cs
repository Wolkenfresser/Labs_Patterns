using DataLensPatterns.Core.Models;

namespace Lab11_DatasetAnalysis.Strategy;

/// <summary>Контекст хранит выбранную стратегию и делегирует ей выполнение.</summary>
public sealed class AnalysisContext
{
    private IAnalysisStrategy _strategy;

    public AnalysisContext(IAnalysisStrategy strategy) => _strategy = strategy;

    public string CurrentStrategy => _strategy.Name;

    public void SetStrategy(IAnalysisStrategy strategy) =>
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));

    public StrategyResult Execute(TabularDataset dataset) => _strategy.Analyze(dataset);
}
