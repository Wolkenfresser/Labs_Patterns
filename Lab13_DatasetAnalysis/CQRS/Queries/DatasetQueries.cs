namespace Lab13_DatasetAnalysis.CQRS.Queries;

public interface IDatasetQuery<T> { }
public sealed record GetDatasetOverviewQuery() : IDatasetQuery<DatasetOverview>;
public sealed record GetColumnProfileQuery(string ColumnName) : IDatasetQuery<ColumnProfile?>;
public sealed record DatasetOverview(string DatasetName, int RowCount, int ColumnCount,
    int MissingCellCount, double CompletenessPercent, long Version);
public sealed record ColumnProfile(string Name, string Kind, int Values, int Missing,
    double? Minimum, double? Maximum, double? Average, double? Median);
