using Lab9_MediatorMemento.Mediator;
using Lab9_MediatorMemento.Memento;
using DataLensPatterns.Core.Models;
using DataLensPatterns.Core.Services;
using DataLensPatterns.Core.Utilities;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("ЛАБОРАТОРНАЯ №9. ПОСРЕДНИК И СНИМОК — ВАРИАНТ 13");
var source = new CsvDatasetReader().Load(SampleDataLocator.Find());
var session = new AnalysisSession(source);
var mediator = new AnalysisMediator(session);
var summary = new SummaryPanel();
var activity = new ActivityPanel();
mediator.Register(summary);
mediator.Register(activity);
var filterPanel = new FilterPanel(mediator);

Console.WriteLine($"Исходное состояние: {session.Dataset.Rows.Count} строк.");
filterPanel.Submit(new NumericFilter("revenue", 50000, 100000));
Console.WriteLine($"После запроса панели фильтра: {session.Dataset.Rows.Count} строк.");
mediator.Undo();
Console.WriteLine($"После восстановления снимка: {session.Dataset.Rows.Count} строк.");
Console.WriteLine($"Сообщений в панели активности: {activity.Messages.Count}.");
