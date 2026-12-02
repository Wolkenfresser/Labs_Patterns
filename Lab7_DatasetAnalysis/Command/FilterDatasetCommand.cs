using DataLensPatterns.Core.Models;
using DataLensPatterns.Core.Services;

namespace Lab7_CommandIterator.Command;

public sealed class FilterDatasetCommand : ICommand
{
    private readonly DatasetWorkspace _workspace;
    private readonly DatasetAnalyzer _analyzer;
    private readonly NumericFilter _filter;
    private TabularDataset? _before;
    private TabularDataset? _after;
    public string Name => $"Фильтр {_filter.ColumnName} [{_filter.Minimum}; {_filter.Maximum}]";

    public FilterDatasetCommand(DatasetWorkspace workspace, NumericFilter filter)
    {
        _workspace = workspace; _filter = filter; _analyzer = new DatasetAnalyzer();
    }

    public void Execute()
    {
        var before = _workspace.Current;
        _before = before;
        _after = _analyzer.FilterNumeric(before, _filter);
        _workspace.Replace(_after);
    }

    public void Undo()
    {
        if (_before is null) throw new InvalidOperationException("Команда ещё не была выполнена.");
        _workspace.Replace(_before);
    }
}
