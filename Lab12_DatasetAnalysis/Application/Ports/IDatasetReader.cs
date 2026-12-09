using DataLensPatterns.Core.Models;

namespace Lab12_DatasetAnalysis.Application.Ports;

/// <summary>Входной порт: приложение не знает, откуда поступает набор данных.</summary>
public interface IDatasetReader
{
    TabularDataset Load(string source);
}
