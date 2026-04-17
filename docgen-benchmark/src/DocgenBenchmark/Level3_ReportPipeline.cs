namespace DocgenBenchmark;

/// <summary>
/// Exception thrown when there is an error in the report pipeline.
/// </summary>
public sealed class ReportPipelineException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReportPipelineException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    public ReportPipelineException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportPipelineException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, or a null reference if no inner exception is specified.</param>
    public ReportPipelineException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

/// <summary>
/// Represents a report pipeline that processes items of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of items to be processed in the report pipeline.</typeparam>
public sealed class ReportPipeline<T> where T : notnull
{
    private readonly Func<T, CancellationToken, Task<string>> _formatLineAsync;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportPipeline{T}"/> class with a specified formatting function.
    /// </summary>
    /// <param name="formatLineAsync">A function that formats a line asynchronously given an item of type <typeparamref name="T"/> and a cancellation token.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="formatLineAsync"/> is null.</exception>
    public ReportPipeline(Func<T, CancellationToken, Task<string>> formatLineAsync)
    {
        ArgumentNullException.ThrowIfNull(formatLineAsync);
        _formatLineAsync = formatLineAsync;
    }

    /// <summary>
    /// Gets the count of the last processed items.
    /// </summary>
    public int LastProcessedCount { get; private set; }

    /// <summary>
    /// Renders a report asynchronously from the specified items and writes it to the provided output.
    /// </summary>
    /// <param name="items">The items to be processed for the report.</param>
    /// <param name="output">The <see cref="TextWriter"/> to write the report to.</param>
    /// <param name="cancellationToken">A cancellation token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation, containing a string that indicates the number of rendered lines.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="items"/> or <paramref name="output"/> is null.</exception>
    /// <exception cref="ReportPipelineException">Thrown when an error occurs while formatting an item.</exception>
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

    /// <summary>
    /// Renders a report asynchronously from the specified source items after projecting them to type <typeparamref name="T"/> and writes it to the provided output.
    /// </summary>
    /// <typeparam name="TSource">The type of the source items to be projected.</typeparam>
    /// <param name="sources">The source items to be processed for the report.</param>
    /// <param name="projector">A function that projects a source item of type <typeparamref name="TSource"/> to an item of type <typeparamref name="T"/>.</param>
    /// <param name="output">The <see cref="TextWriter"/> to write the report to.</param>
    /// <param name="cancellationToken">A cancellation token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation, containing a string that indicates the number of rendered lines.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="sources"/> or <paramref name="projector"/> is null.</exception>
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