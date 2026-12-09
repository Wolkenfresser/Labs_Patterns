using DataLensPatterns.Core.Models;
using DataLensPatterns.Core.Services;

namespace Lab11_DatasetAnalysis.Strategy;

public sealed class FullStatisticsStrategy : IAnalysisStrategy
{
    private readonly DatasetAnalyzer _analyzer;

    public FullStatisticsStrategy(DatasetAnalyzer analyzer) => _analyzer = analyzer;

    public string Name => "Полная статистика";

    public StrategyResult Analyze(TabularDataset dataset)
    {
        var report = _analyzer.Analyze(dataset);
        return new StrategyResult(Name, report,
            "Рассчитаны типы столбцов, пропуски, минимум, максимум, среднее и медиана.");
    }
}

public sealed class RevenueThresholdStrategy : IAnalysisStrategy
{
    private readonly DatasetAnalyzer _analyzer;
    private readonly double _minimumRevenue;

    public RevenueThresholdStrategy(DatasetAnalyzer analyzer, double minimumRevenue)
    {
        if (!double.IsFinite(minimumRevenue) || minimumRevenue < 0)
            throw new ArgumentOutOfRangeException(nameof(minimumRevenue));
        _analyzer = analyzer;
        _minimumRevenue = minimumRevenue;
    }

    public string Name => $"Выручка не ниже {_minimumRevenue:0}";

    public StrategyResult Analyze(TabularDataset dataset)
    {
        var filtered = _analyzer.FilterNumeric(dataset,
            new NumericFilter("revenue", _minimumRevenue, double.MaxValue));
        var report = _analyzer.Analyze(filtered);
        return new StrategyResult(Name, report,
            $"Для анализа оставлены записи с revenue >= {_minimumRevenue:0}.");
    }
}

public sealed class CompletenessStrategy : IAnalysisStrategy
{
    private readonly DatasetAnalyzer _analyzer;

    public CompletenessStrategy(DatasetAnalyzer analyzer) => _analyzer = analyzer;

    public string Name => "Аудит заполненности";

    public StrategyResult Analyze(TabularDataset dataset)
    {
        var report = _analyzer.Analyze(dataset);
        return new StrategyResult(Name, report,
            $"Найдено пропусков: {report.MissingCellCount}; заполненность: {report.CompletenessPercent:0.00}%.");
    }
}
