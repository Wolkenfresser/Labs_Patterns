using DataLensPatterns.Core.Models;

namespace Lab11_DatasetAnalysis.Strategy;

public sealed record StrategyResult(string StrategyName, AnalysisReport Report, string Explanation);

/// <summary>Общий контракт взаимозаменяемых алгоритмов анализа.</summary>
public interface IAnalysisStrategy
{
    string Name { get; }
    StrategyResult Analyze(TabularDataset dataset);
}
