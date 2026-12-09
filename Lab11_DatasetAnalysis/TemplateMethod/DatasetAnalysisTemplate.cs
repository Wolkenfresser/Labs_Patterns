using DataLensPatterns.Core.Models;
using DataLensPatterns.Core.Services;

namespace Lab11_DatasetAnalysis.TemplateMethod;

/// <summary>Фиксирует порядок этапов анализа, оставляя отдельные шаги наследникам.</summary>
public abstract class DatasetAnalysisTemplate
{
    protected abstract string WorkflowName { get; }
    protected abstract TabularDataset LoadDataset();

    public AnalysisReport Run()
    {
        Console.WriteLine($"[Template Method] {WorkflowName}");
        var dataset = LoadDataset();
        Validate(dataset);
        BeforeAnalysis(dataset);
        var report = Analyze(dataset);
        AfterAnalysis(report);
        PrintSummary(report);
        return report;
    }

    protected virtual void Validate(TabularDataset dataset) => new DatasetValidator().Validate(dataset);
    protected virtual void BeforeAnalysis(TabularDataset dataset) { }
    protected virtual AnalysisReport Analyze(TabularDataset dataset) => new DatasetAnalyzer().Analyze(dataset);
    protected virtual void AfterAnalysis(AnalysisReport report) { }

    protected virtual void PrintSummary(AnalysisReport report)
    {
        Console.WriteLine($"  Набор: {report.DatasetName}; строк: {report.RowCount}; столбцов: {report.ColumnCount}.");
        Console.WriteLine($"  Пропусков: {report.MissingCellCount}; заполненность: {report.CompletenessPercent:0.00}%.");
    }
}
