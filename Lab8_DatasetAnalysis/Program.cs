using Lab8_ChainOfResponsibility.Chain;
using DataLensPatterns.Core.Services;
using DataLensPatterns.Core.Utilities;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("ЛАБОРАТОРНАЯ №8. ЦЕПОЧКА ОБЯЗАННОСТЕЙ — ВАРИАНТ 13");
var dataset = new CsvDatasetReader().Load(SampleDataLocator.Find());
Console.WriteLine($"Проверяем набор '{dataset.Name}': {dataset.Rows.Count} строк, {dataset.Columns.Count} столбцов.\n");

var pipeline = new DatasetQualityPipeline();
var result = pipeline.Validate(dataset);
foreach (var diagnostic in result.Diagnostics) Console.WriteLine(diagnostic);
Console.WriteLine(result.IsRejected
    ? "ИТОГ: набор отклонён, последующие проверки остановлены."
    : "ИТОГ: обязательные проверки пройдены, набор можно передать на анализ.");
