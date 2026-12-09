using DataLensPatterns.Core.Models;
using Lab12_DatasetAnalysis.Application.Ports;

namespace Lab12_DatasetAnalysis.Application.UseCases;

/// <summary>Сценарий приложения зависит только от портов, а не от файловой системы.</summary>
public sealed class AnalyzeDatasetUseCase
{
    private readonly IDatasetReader _reader;
    private readonly IAnalysisService _analysis;

    public AnalyzeDatasetUseCase(IDatasetReader reader, IAnalysisService analysis)
    {
        _reader = reader;
        _analysis = analysis;
    }

    public AnalysisReport Execute(string source)
    {
        if (string.IsNullOrWhiteSpace(source))
            throw new ArgumentException("Не указан источник данных.", nameof(source));
        var dataset = _reader.Load(source);
        return _analysis.Analyze(dataset);
    }
}
