namespace DocgenBenchmark;

public sealed class ReportPipelineException : Exception
{
    public ReportPipelineException(string message) : base(message)
    {
    }

    public ReportPipelineException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

public sealed class ReportPipeline<T> where T : notnull
{
    private readonly Func<T, CancellationToken, Task<string>> _formatLineAsync;

    public ReportPipeline(Func<T, CancellationToken, Task<string>> formatLineAsync)
    {
        ArgumentNullException.ThrowIfNull(formatLineAsync);
        _formatLineAsync = formatLineAsync;
    }

    public int LastProcessedCount { get; private set; }

    public async Task<string> RenderReportAsync(
        IEnumerable<T> items,
        TextWriter output,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(output);

        LastProcessedCount = 0;

        foreach (var item in items)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string line;
            try
            {
                line = await _formatLineAsync(item, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw new ReportPipelineException($"Failed to format item of type {typeof(T).Name}.", ex);
            }

            if (string.IsNullOrEmpty(line))
            {
                continue;
            }

            await output.WriteLineAsync(line.AsMemory(), cancellationToken).ConfigureAwait(false);
            LastProcessedCount++;
        }

        return $"Rendered {LastProcessedCount} lines.";
    }

    public Task<string> RenderMappedAsync<TSource>(
        IEnumerable<TSource> sources,
        Func<TSource, T> projector,
        TextWriter output,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sources);
        ArgumentNullException.ThrowIfNull(projector);

        IEnumerable<T> Projected()
        {
            foreach (var s in sources)
            {
                yield return projector(s);
            }
        }

        return RenderReportAsync(Projected(), output, cancellationToken);
    }
}
