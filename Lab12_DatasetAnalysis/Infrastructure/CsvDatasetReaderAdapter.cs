using DataLensPatterns.Core.Models;
using DataLensPatterns.Core.Services;
using Lab12_DatasetAnalysis.Application.Ports;

namespace Lab12_DatasetAnalysis.Infrastructure;

/// <summary>Адаптер инфраструктуры, реализующий входной порт средствами CSV.</summary>
public sealed class CsvDatasetReaderAdapter : IDatasetReader
{
    private readonly CsvDatasetReader _reader = new();
    public TabularDataset Load(string source) => _reader.Load(source);
}
