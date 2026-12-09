using System.Collections.Concurrent;
using System.Globalization;
using System.Threading.Channels;
using DataLensPatterns.Core.Models;

namespace Lab15_DatasetAnalysis.Concurrency;

/// <summary>
/// Producer формирует ограниченную очередь частей; Consumers обрабатывают её
/// задачами Thread Pool. TaskCompletionSource играет роль Promise, Task — Future.
/// </summary>
public sealed class ParallelDatasetPipeline
{
    public async Task<PipelineResult> RunAsync(TabularDataset dataset,
        int workerCount = 3, int chunkSize = 3, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        if (workerCount <= 0) throw new ArgumentOutOfRangeException(nameof(workerCount));
        if (chunkSize <= 0) throw new ArgumentOutOfRangeException(nameof(chunkSize));
        if (!dataset.Columns.Contains("revenue", StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Для параллельного расчёта требуется столбец revenue.", nameof(dataset));

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var channel = Channel.CreateBounded<AnalysisChunk>(new BoundedChannelOptions(workerCount * 2)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleWriter = true,
            SingleReader = false
        });
        var processed = new ConcurrentBag<ChunkStatistics>();
        var promise = new TaskCompletionSource<PipelineResult>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        var producer = Task.Run(async () =>
        {
            try
            {
                var index = 0;
                for (var offset = 0; offset < dataset.Rows.Count; offset += chunkSize)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var rows = dataset.Rows.Skip(offset).Take(chunkSize).ToArray();
                    await channel.Writer.WriteAsync(new AnalysisChunk(index++, rows), cancellationToken);
                }
                channel.Writer.TryComplete();
            }
            catch (Exception exception)
            {
                channel.Writer.TryComplete(exception);
                throw;
            }
        });

        var consumers = Enumerable.Range(0, workerCount).Select(_ => Task.Run(async () =>
        {
            await foreach (var chunk in channel.Reader.ReadAllAsync(cancellationToken))
            {
                cancellationToken.ThrowIfCancellationRequested();
                processed.Add(AnalyzeChunk(chunk));
            }
        })).ToArray();

        try
        {
            await Task.WhenAll(consumers.Prepend(producer));
            var chunks = processed.OrderBy(x => x.ChunkIndex).ToArray();
            var allMinimums = chunks.Where(x => x.MinimumRevenue.HasValue).Select(x => x.MinimumRevenue!.Value).ToArray();
            var allMaximums = chunks.Where(x => x.MaximumRevenue.HasValue).Select(x => x.MaximumRevenue!.Value).ToArray();
            stopwatch.Stop();
            promise.TrySetResult(new PipelineResult(
                chunks.Sum(x => x.RowCount), chunks.Length, workerCount,
                chunks.Sum(x => x.RevenueSum),
                allMinimums.Length == 0 ? null : allMinimums.Min(),
                allMaximums.Length == 0 ? null : allMaximums.Max(), stopwatch.Elapsed));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            channel.Writer.TryComplete();
            promise.TrySetCanceled(cancellationToken);
        }
        catch (Exception exception)
        {
            channel.Writer.TryComplete(exception);
            promise.TrySetException(exception);
        }

        return await promise.Task;
    }

    private static ChunkStatistics AnalyzeChunk(AnalysisChunk chunk)
    {
        var revenues = new List<double>();
        foreach (var row in chunk.Rows)
        {
            if (row.TryGetValue("revenue", out var raw) &&
                double.TryParse(raw, NumberStyles.Float | NumberStyles.AllowThousands,
                    CultureInfo.InvariantCulture, out var value) && double.IsFinite(value))
                revenues.Add(value);
        }

        return new ChunkStatistics(chunk.Index, chunk.Rows.Count, revenues.Sum(),
            revenues.Count == 0 ? null : revenues.Min(),
            revenues.Count == 0 ? null : revenues.Max());
    }
}
