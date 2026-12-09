using DataLensPatterns.Core.Models;
using DataLensPatterns.Core.Services;
using Lab12_DatasetAnalysis.Application.Ports;

namespace Lab12_DatasetAnalysis.Infrastructure;

/// <summary>Адаптер общей библиотеки аналитики к прикладному порту.</summary>
public sealed class DatasetAnalyzerAdapter : IAnalysisService
{
    private readonly DatasetAnalyzer _analyzer = new();
    public AnalysisReport Analyze(TabularDataset dataset) => _analyzer.Analyze(dataset);
}
