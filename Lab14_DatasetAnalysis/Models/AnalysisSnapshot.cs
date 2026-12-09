using DataLensPatterns.Core.Models;

namespace Lab14_DatasetAnalysis.Models;

/// <summary>Сохранённая сводка анализа — объект предметной области хранилища.</summary>
public sealed record AnalysisSnapshot(
    Guid Id,
    string DatasetName,
    DateTime CreatedAtUtc,
    int RowCount,
    int ColumnCount,
    int MissingCellCount,
    double CompletenessPercent,
    string? FilterDescription)
{
    public static AnalysisSnapshot From(AnalysisReport report, string? filterDescription = null) =>
        new(Guid.NewGuid(), report.DatasetName, DateTime.UtcNow, report.RowCount,
            report.ColumnCount, report.MissingCellCount, report.CompletenessPercent,
            filterDescription);
}
