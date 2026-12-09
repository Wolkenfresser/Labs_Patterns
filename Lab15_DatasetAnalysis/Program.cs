using Lab15_DatasetAnalysis.Concurrency;
using DataLensPatterns.Core.Services;
using DataLensPatterns.Core.Utilities;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("ЛАБОРАТОРНАЯ №15. PRODUCER-CONSUMER И АСИНХРОННАЯ ОБРАБОТКА — ВАРИАНТ 13");
var dataset = new CsvDatasetReader().Load(SampleDataLocator.Find());
var pipeline = new ParallelDatasetPipeline();
var result = await pipeline.RunAsync(dataset, workerCount: 3, chunkSize: 3);

Console.WriteLine($"Обработано строк: {result.ProcessedRows}");
Console.WriteLine($"Частей очереди: {result.ChunkCount}; потребителей: {result.WorkerCount}");
Console.WriteLine($"Суммарная выручка: {result.RevenueSum:0.##}");
Console.WriteLine($"Минимальная выручка: {result.MinimumRevenue:0.##}; максимальная: {result.MaximumRevenue:0.##}");
Console.WriteLine($"Время выполнения: {result.Elapsed.TotalMilliseconds:0.##} мс");
Console.WriteLine("Результат вернулся через Task<PipelineResult> (Future), обещание завершения — TaskCompletionSource (Promise).");
