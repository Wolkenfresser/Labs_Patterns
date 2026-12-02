using DataLensPatterns.Core.Models;

namespace Lab6_DatasetAnalysis.Core;

/// <summary>Общий интерфейс субъекта и заместителя.</summary>
public interface IDatasetService
{
    TabularDataset Load(string path);
}
