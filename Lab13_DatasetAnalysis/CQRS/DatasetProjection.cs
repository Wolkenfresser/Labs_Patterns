using DataLensPatterns.Core.Services;
using Lab13_DatasetAnalysis.CQRS.Stores;

namespace Lab13_DatasetAnalysis.CQRS;

/// <summary>Проектор преобразует write model в готовую read model.</summary>
public sealed class DatasetProjection
{
    private readonly DatasetAnalyzer _analyzer = new();
    private readonly DatasetReadStore _readStore;

    public DatasetProjection(DatasetReadStore readStore) => _readStore = readStore;

    public void Refresh(DatasetWriteStore writeStore)
    {
        if (writeStore.Dataset is null)
            throw new InvalidOperationException("Сначала необходимо загрузить набор данных.");
        _readStore.Publish(_analyzer.Analyze(writeStore.Dataset), writeStore.Version);
    }
}
