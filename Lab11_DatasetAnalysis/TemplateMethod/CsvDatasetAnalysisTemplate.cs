using DataLensPatterns.Core.Models;
using DataLensPatterns.Core.Services;

namespace Lab11_DatasetAnalysis.TemplateMethod;

public sealed class CsvDatasetAnalysisTemplate : DatasetAnalysisTemplate
{
    private readonly string _filePath;

    public CsvDatasetAnalysisTemplate(string filePath) => _filePath = filePath;

    protected override string WorkflowName => "Стандартный сценарий анализа CSV";

    protected override TabularDataset LoadDataset() => new CsvDatasetReader().Load(_filePath);

    protected override void BeforeAnalysis(TabularDataset dataset) =>
        Console.WriteLine($"  Загружен CSV: {dataset.Rows.Count} строк, {dataset.Columns.Count} столбцов.");

    protected override void AfterAnalysis(AnalysisReport report) =>
        Console.WriteLine("  Этап анализа завершён; отчёт готов к отображению или экспорту.");
}
