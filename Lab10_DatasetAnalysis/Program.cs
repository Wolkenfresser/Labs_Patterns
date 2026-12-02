using Lab10_ObserverState.Observer;
using Lab10_ObserverState.State;
using DataLensPatterns.Core.Services;
using DataLensPatterns.Core.Utilities;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("ЛАБОРАТОРНАЯ №10. НАБЛЮДАТЕЛЬ И СОСТОЯНИЕ — ВАРИАНТ 13");
var dataset = new CsvDatasetReader().Load(SampleDataLocator.Find());
var workflow = new AnalysisWorkflow(dataset);
var consoleObserver = new ConsoleAnalysisObserver();
var statisticsObserver = new AnalysisStatisticsObserver();
workflow.Subscribe(consoleObserver);
workflow.Subscribe(statisticsObserver);

Console.WriteLine($"Начальное состояние: {workflow.StateName}.");
var report = workflow.Run();
Console.WriteLine($"Текущее состояние: {workflow.StateName}; строк в отчёте: {report?.RowCount ?? 0}.");
workflow.Unsubscribe(consoleObserver);
workflow.Run();
Console.WriteLine($"Повторный запуск завершён. Состояние: {workflow.StateName}.");
Console.WriteLine($"Статистика наблюдателя: переходов={statisticsObserver.TransitionCount}, завершённых анализов={statisticsObserver.CompletedCount}.");
