using Lab12_DatasetAnalysis.Application.UseCases;
using Lab12_DatasetAnalysis.Infrastructure;
using DataLensPatterns.Core.Utilities;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("ЛАБОРАТОРНАЯ №12. CLEAN ARCHITECTURE — ВАРИАНТ 13");

// Composition Root: только внешний слой знает о конкретных адаптерах.
var reader = new CsvDatasetReaderAdapter();
var analyzer = new DatasetAnalyzerAdapter();
var useCase = new AnalyzeDatasetUseCase(reader, analyzer);

var report = useCase.Execute(SampleDataLocator.Find());
Console.WriteLine($"Набор: {report.DatasetName}");
Console.WriteLine($"Размер: {report.RowCount} x {report.ColumnCount}");
Console.WriteLine($"Пропущенных ячеек: {report.MissingCellCount}");
Console.WriteLine($"Заполненность: {report.CompletenessPercent:0.00}%");
Console.WriteLine("Зависимости направлены внутрь: Use Case работает через интерфейсы портов.");
