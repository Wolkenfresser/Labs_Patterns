using DataLensPatterns.Core.Models;
using DataLensPatterns.Core.Services;

namespace Lab6_DatasetAnalysis.Core;

/// <summary>Реальный субъект: фактически читает CSV с диска.</summary>
public sealed class CsvDatasetService : IDatasetService
{
    private readonly CsvDatasetReader _reader = new();
    public int PhysicalLoadCount { get; private set; }

    public TabularDataset Load(string path)
    {
        PhysicalLoadCount++;
        return _reader.Load(path);
    }
}
