using Lab13_DatasetAnalysis.CQRS;
using Lab13_DatasetAnalysis.CQRS.Commands;
using Lab13_DatasetAnalysis.CQRS.Queries;
using Lab13_DatasetAnalysis.CQRS.Stores;
using DataLensPatterns.Core.Services;
using DataLensPatterns.Core.Utilities;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("ЛАБОРАТОРНАЯ №13. CQRS — ВАРИАНТ 13");
var dataset = new CsvDatasetReader().Load(SampleDataLocator.Find());
var writeStore = new DatasetWriteStore();
var readStore = new DatasetReadStore();
var projection = new DatasetProjection(readStore);
var commands = new DatasetCommandService(writeStore, projection);
var queries = new DatasetQueryService(readStore);

commands.Handle(new ReplaceDatasetCommand(dataset));
Print(queries.Handle(new GetDatasetOverviewQuery()), "После загрузки");
commands.Handle(new FilterNumericCommand("revenue", 20000, 90000));
Print(queries.Handle(new GetDatasetOverviewQuery()), "После команды фильтрации");
var revenue = queries.Handle(new GetColumnProfileQuery("revenue"));
Console.WriteLine($"Профиль revenue: min={revenue?.Minimum:0.##}; max={revenue?.Maximum:0.##}; " +
                  $"среднее={revenue?.Average:0.##}.");

static void Print(DatasetOverview x, string title) =>
    Console.WriteLine($"{title}: {x.RowCount} строк; {x.ColumnCount} столбцов; " +
                      $"пропусков={x.MissingCellCount}; заполненность={x.CompletenessPercent:0.00}%; версия={x.Version}.");
