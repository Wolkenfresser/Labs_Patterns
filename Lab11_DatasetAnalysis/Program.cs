using Lab11_DatasetAnalysis.Strategy;
using Lab11_DatasetAnalysis.TemplateMethod;
using DataLensPatterns.Core.Services;
using DataLensPatterns.Core.Utilities;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("ЛАБОРАТОРНАЯ №11. СТРАТЕГИЯ И ШАБЛОННЫЙ МЕТОД — ВАРИАНТ 13");
var path = SampleDataLocator.Find();
var dataset = new CsvDatasetReader().Load(path);
var analyzer = new DatasetAnalyzer();

var context = new AnalysisContext(new FullStatisticsStrategy(analyzer));
Print(context.Execute(dataset));
context.SetStrategy(new RevenueThresholdStrategy(analyzer, 50000));
Print(context.Execute(dataset));
context.SetStrategy(new CompletenessStrategy(analyzer));
Print(context.Execute(dataset));

Console.WriteLine("\nДемонстрация Template Method:");
_ = new CsvDatasetAnalysisTemplate(path).Run();

static void Print(StrategyResult result)
{
    Console.WriteLine($"\nСтратегия: {result.StrategyName}");
    Console.WriteLine($"  {result.Explanation}");
    Console.WriteLine($"  Результат: строк={result.Report.RowCount}; пропусков={result.Report.MissingCellCount}; " +
                      $"заполненность={result.Report.CompletenessPercent:0.00}%.");
}
