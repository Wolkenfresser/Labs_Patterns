using Lab7_CommandIterator.Command;
using Lab7_CommandIterator.Iterator;
using DataLensPatterns.Core.Models;
using DataLensPatterns.Core.Services;
using DataLensPatterns.Core.Utilities;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("ЛАБОРАТОРНАЯ №7. КОМАНДА И ИТЕРАТОР — ВАРИАНТ 13");
var dataset = new CsvDatasetReader().Load(SampleDataLocator.Find());
var workspace = new DatasetWorkspace(dataset);
var invoker = new CommandInvoker();
Console.WriteLine($"Исходный набор: {workspace.Current.Rows.Count} строк.");

invoker.Execute(new FilterDatasetCommand(workspace, new NumericFilter("revenue", 20000, 90000)));
Console.WriteLine($"После фильтра: {workspace.Current.Rows.Count} строк.");
invoker.Execute(new SortDatasetCommand(workspace, "revenue", descending: true));
Console.WriteLine($"После сортировки: {workspace.Current.Rows.Count} строк; первая выручка={workspace.Current.Rows[0]["revenue"]}.");

Console.WriteLine("\n[Iterator] Последовательный обход первых трёх строк:");
var rows = new DatasetRowCollection(workspace.Current.Rows);
using var iterator = rows.GetEnumerator();
var shown = 0;
while (shown < 3 && iterator.MoveNext())
{
    var row = iterator.Current;
    Console.WriteLine($"{row["id"]}: {row["product"]} / {row["region"]} / {row["revenue"]}");
    shown++;
}

invoker.Undo();
Console.WriteLine($"После отмены сортировки: {workspace.Current.Rows.Count} строк.");
invoker.Undo();
Console.WriteLine($"После отмены фильтра: {workspace.Current.Rows.Count} строк.");
Console.WriteLine($"Команд осталось в истории: {invoker.HistoryCount}.");
