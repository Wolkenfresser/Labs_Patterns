using DataLensPatterns.Core.Models;

namespace Lab13_DatasetAnalysis.CQRS.Stores;

/// <summary>Модель записи. Изменяется только обработчиком команд.</summary>
public sealed class DatasetWriteStore
{
    public TabularDataset? Dataset { get; set; }
    public long Version { get; set; }
}

/// <summary>Модель чтения. Содержит подготовленную проекцию, а не команды изменения.</summary>
public sealed class DatasetReadStore
{
    public AnalysisReport? Report { get; private set; }
    public long Version { get; private set; }

    public void Publish(AnalysisReport report, long version)
    {
        Report = report;
        Version = version;
    }
}
