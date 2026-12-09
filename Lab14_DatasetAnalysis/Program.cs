using Lab14_DatasetAnalysis.Models;
using Lab14_DatasetAnalysis.UnitOfWork;
using DataLensPatterns.Core.Services;
using DataLensPatterns.Core.Utilities;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("ЛАБОРАТОРНАЯ №14. REPOSITORY И UNIT OF WORK — ВАРИАНТ 13");
var samplePath = SampleDataLocator.Find();
var datasetsDirectory = Path.GetDirectoryName(samplePath)!;
var projectRoot = Directory.GetParent(datasetsDirectory)!.FullName;
var storagePath = Path.Combine(projectRoot, "artifacts", "lab14", "analysis-history.json");

var dataset = new DataLensPatterns.Core.Services.CsvDatasetReader().Load(samplePath);
var report = new DatasetAnalyzer().Analyze(dataset);

using (var unitOfWork = new JsonAnalysisUnitOfWork(storagePath))
{
    var snapshot = AnalysisSnapshot.From(report, "Исходный демонстрационный набор");
    unitOfWork.Analyses.Add(snapshot);
    unitOfWork.Commit();
    Console.WriteLine($"Сохранена запись: {snapshot.Id}");

    var uncommitted = AnalysisSnapshot.From(report, "Пробная запись для Rollback");
    unitOfWork.Analyses.Add(uncommitted);
    unitOfWork.Rollback();
    Console.WriteLine("Незавершённое изменение отменено через Rollback.");

    var saved = unitOfWork.Analyses.GetAll();
    Console.WriteLine($"Записей в хранилище после Rollback: {saved.Count}.");
    Console.WriteLine($"Файл хранилища: {storagePath}");
}
