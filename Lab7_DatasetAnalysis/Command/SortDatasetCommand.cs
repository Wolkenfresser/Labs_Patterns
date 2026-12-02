using System.Globalization;
using DataLensPatterns.Core.Models;

namespace Lab7_CommandIterator.Command;

public sealed class SortDatasetCommand : ICommand
{
    private readonly DatasetWorkspace _workspace;
    private readonly string _column;
    private readonly bool _descending;
    private TabularDataset? _before;
    public string Name => $"Сортировка по {_column} ({(_descending ? "убыв." : "возр.")})";

    public SortDatasetCommand(DatasetWorkspace workspace, string column, bool descending = false)
    {
        _workspace = workspace; _column = column; _descending = descending;
    }

    public void Execute()
    {
        var before = _workspace.Current;
        _before = before;
        if (!before.Columns.Contains(_column, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException($"Столбец '{_column}' не найден.", nameof(_column));
        var ordered = _descending
            ? before.Rows.OrderByDescending(r => SortKey(r[_column])).ToList()
            : before.Rows.OrderBy(r => SortKey(r[_column])).ToList();
        _workspace.Replace(new TabularDataset(before.Name + "_sorted", before.Columns, ordered));
    }

    public void Undo()
    {
        if (_before is null) throw new InvalidOperationException("Команда ещё не была выполнена.");
        _workspace.Replace(_before);
    }

    private static (int Kind, double Number, string Text) SortKey(string? value)
    {
        if (double.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture, out var number) && double.IsFinite(number))
            return (0, number, string.Empty);
        return (1, 0, value ?? string.Empty);
    }
}
