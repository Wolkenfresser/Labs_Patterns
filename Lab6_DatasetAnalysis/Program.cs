using Lab6_DatasetAnalysis.Core;
using Lab6_DatasetAnalysis.Proxy;
using DataLensPatterns.Core.Services;
using DataLensPatterns.Core.Utilities;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("ЛАБОРАТОРНАЯ №6. ЗАМЕСТИТЕЛЬ — ВАРИАНТ 13");
Console.WriteLine("Интерактивный анализ набора данных\n");

var dataRoot = Path.GetDirectoryName(SampleDataLocator.Find())!;
var csvPath = Path.Combine(dataRoot, "sample_sales.csv");
var proxy = new DatasetServiceProxy(dataRoot);
Console.WriteLine($"Реальный загрузчик создан до запроса: {proxy.IsRealSubjectCreated}");

var first = proxy.Load(csvPath);
Console.WriteLine($"Первое обращение: загружено {first.Rows.Count} строк; физических чтений: {proxy.PhysicalLoadCount}.");
var second = proxy.Load(csvPath);
Console.WriteLine($"Повторное обращение: тот же объект={ReferenceEquals(first, second)}; физических чтений: {proxy.PhysicalLoadCount}.");

var report = new DatasetAnalyzer().Analyze(second);
Console.WriteLine($"Анализ через полученный набор: {report.RowCount} строк, {report.ColumnCount} столбцов, заполненность {report.CompletenessPercent:F2}%.");
Console.WriteLine($"Кэш прокси содержит файлов: {proxy.CachedFileCount}.");
Console.WriteLine("Заместитель контролирует каталог, лениво создаёт субъект и возвращает кэшированный результат.");
