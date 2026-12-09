using DataLensPatterns.Core.Models;

namespace Lab12_DatasetAnalysis.Application.Ports;

/// <summary>Порт аналитики: конкретная реализация может быть заменена.</summary>
public interface IAnalysisService
{
    AnalysisReport Analyze(TabularDataset dataset);
}
