namespace Lab15_DatasetAnalysis.Concurrency;

public sealed record AnalysisChunk(int Index,
    IReadOnlyList<IReadOnlyDictionary<string, string?>> Rows);

public sealed record ChunkStatistics(int ChunkIndex, int RowCount,
    double RevenueSum, double? MinimumRevenue, double? MaximumRevenue);

public sealed record PipelineResult(int ProcessedRows, int ChunkCount, int WorkerCount,
    double RevenueSum, double? MinimumRevenue, double? MaximumRevenue, TimeSpan Elapsed);
