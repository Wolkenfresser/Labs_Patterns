using DataLensPatterns.Core.Models;
using DataLensPatterns.Core.Services;
using Lab13_DatasetAnalysis.CQRS.Commands;
using Lab13_DatasetAnalysis.CQRS.Stores;

namespace Lab13_DatasetAnalysis.CQRS;

/// <summary>Сервис команд меняет состояние; запросы чтения в нём не выполняются.</summary>
public sealed class DatasetCommandService
{
    private readonly DatasetWriteStore _writeStore;
    private readonly DatasetProjection _projection;
    private readonly DatasetAnalyzer _analyzer = new();

    public DatasetCommandService(DatasetWriteStore writeStore, DatasetProjection projection)
    {
        _writeStore = writeStore;
        _projection = projection;
    }

    public void Handle(IDatasetCommand command)
    {
        switch (command)
        {
            case ReplaceDatasetCommand replace:
                _writeStore.Dataset = replace.Dataset;
                break;
            case FilterNumericCommand filter:
                if (_writeStore.Dataset is null)
                    throw new InvalidOperationException("Нельзя фильтровать: набор ещё не загружен.");
                _writeStore.Dataset = _analyzer.FilterNumeric(_writeStore.Dataset,
                    new NumericFilter(filter.Column, filter.Minimum, filter.Maximum));
                break;
            default:
                throw new NotSupportedException($"Команда {command.GetType().Name} не поддерживается.");
        }

        _writeStore.Version++;
        _projection.Refresh(_writeStore);
    }
}
