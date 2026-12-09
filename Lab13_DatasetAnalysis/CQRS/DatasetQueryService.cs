using Lab13_DatasetAnalysis.CQRS.Queries;
using Lab13_DatasetAnalysis.CQRS.Stores;

namespace Lab13_DatasetAnalysis.CQRS;

/// <summary>Сервис запросов читает только read model и не меняет состояние.</summary>
public sealed class DatasetQueryService
{
    private readonly DatasetReadStore _readStore;

    public DatasetQueryService(DatasetReadStore readStore) => _readStore = readStore;

    public DatasetOverview Handle(GetDatasetOverviewQuery query)
    {
        var report = _readStore.Report ?? throw new InvalidOperationException("Read model ещё не построена.");
        return new DatasetOverview(report.DatasetName, report.RowCount, report.ColumnCount,
            report.MissingCellCount, report.CompletenessPercent, _readStore.Version);
    }

    public ColumnProfile? Handle(GetColumnProfileQuery query)
    {
        var report = _readStore.Report ?? throw new InvalidOperationException("Read model ещё не построена.");
        var column = report.Columns.FirstOrDefault(x =>
            string.Equals(x.Name, query.ColumnName, StringComparison.OrdinalIgnoreCase));
        return column is null ? null : new ColumnProfile(column.Name, column.Kind.ToString(),
            column.ValueCount, column.MissingCount, column.Minimum, column.Maximum,
            column.Average, column.Median);
    }
}
