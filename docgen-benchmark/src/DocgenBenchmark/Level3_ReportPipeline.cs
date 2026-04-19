namespace DocgenBenchmark;

/// <summary>
/// Represents errors that occur during report processing in the <see cref="ReportPipeline{T}"/>.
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
    /// <param name="innerException">The exception that is the cause of the current exception, or <see langword="null"/> if no inner exception is specified.</param>
    public ReportPipelineException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

/// <summary>
/// Processes reports by formatting and rendering items of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of items to process, which must not be <see langword="null"/>.</typeparam>
public sealed class ReportPipeline<T> where T : notnull
{
    private readonly Func<T, CancellationToken, Task<string>> _formatLineAsync;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportPipeline{T}"/> class with a specified formatting function.
    /// </summary>
    /// <param name="formatLineAsync">A function that formats an item of type <typeparamref name="T"/> asynchronously.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="formatLineAsync"/> is <see langword="null"/>.</exception>
    public ReportPipeline(Func<T, CancellationToken, Task<string>> formatLineAsync)
    {
        ArgumentNullException.ThrowIfNull(formatLineAsync);
        _formatLineAsync = formatLineAsync;
    }

    /// <summary>
    /// Gets the count of items that have been processed by the report pipeline.
    /// </summary>
    public int LastProcessedCount { get; private set; }

    /// <summary>
    /// Renders a report by processing a collection of items and writing the output to a specified <see cref="TextWriter"/>.
    /// </summary>
    /// <param name="items">The collection of items to process.</param>
    /// <param name="output">The <see cref="TextWriter"/> to write the rendered report to.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation, containing a message indicating the number of lines rendered.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="items"/> or <paramref name="output"/> is <see langword="null"/>.</exception>
    /// <exception cref="ReportPipelineException">Thrown when formatting an item fails.</exception>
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
    /// Renders a report by mapping a collection of source items to target items and writing the output to a specified <see cref="TextWriter"/>.
    /// </summary>
    /// <typeparam name="TSource">The type of the source items.</typeparam>
    /// <param name="sources">The collection of source items to process.</param>
    /// <param name="projector">A function that projects a source item of type <typeparamref name="TSource"/> to an item of type <typeparamref name="T"/>.</param>
    /// <param name="output">The <see cref="TextWriter"/> to write the rendered report to.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation, containing the result of the report rendering.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="sources"/> or <paramref name="projector"/> is <see langword="null"/>.</exception>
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