using DataLensPatterns.Core.Models;

namespace Lab13_DatasetAnalysis.CQRS.Commands;

public interface IDatasetCommand { }
public sealed record ReplaceDatasetCommand(TabularDataset Dataset) : IDatasetCommand;
public sealed record FilterNumericCommand(string Column, double Minimum, double Maximum) : IDatasetCommand;
