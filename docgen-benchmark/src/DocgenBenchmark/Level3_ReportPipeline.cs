namespace DocgenBenchmark;

/// <summary>
/// Represents an exception that occurs during the report pipeline processing.
/// </summary>
public sealed class ReportPipelineException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReportPipelineException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception. Must not be <see langword="null"/> or empty.</param>
    public ReportPipelineException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportPipelineException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception. Must not be <see langword="null"/> or empty.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, or <see langword="null"/> if no inner exception is specified.</param>
    public ReportPipelineException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

/// <summary>
/// Provides functionality to render reports based on a collection of items of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of items to be processed in the report. Must be a non-nullable type.</typeparam>
public sealed class ReportPipeline<T> where T : notnull
{
    private readonly Func<T, CancellationToken, Task<string>> _formatLineAsync;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportPipeline{T}"/> class with a specified asynchronous formatting function.
    /// </summary>
    /// <param name="formatLineAsync">The asynchronous function used to format each item into a string. Must not be <see langword="null"/>.</param>
    /// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="formatLineAsync"/> is <see langword="null"/>.</exception>
    public ReportPipeline(Func<T, CancellationToken, Task<string>> formatLineAsync)
    {
        ArgumentNullException.ThrowIfNull(formatLineAsync);
        _formatLineAsync = formatLineAsync;
    }

    /// <summary>
    /// Gets the count of items that have been processed in the report.
    /// </summary>
    public int LastProcessedCount { get; private set; }

    /// <summary>
    /// Renders a report based on the specified collection of items and writes it to the provided output.
    /// </summary>
    /// <param name="items">The collection of items to be included in the report. Must not be <see langword="null"/>.</param>
    /// <param name="output">The <see cref="TextWriter"/> to which the report will be written. Must not be <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token to monitor for cancellation requests. Defaults to <see langword="default"/>.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a summary string indicating the number of lines rendered.</returns>
    /// <exception cref="T:DocgenBenchmark.ReportPipelineException">Thrown when an error occurs while formatting an item.</exception>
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
    /// Renders a report based on a collection of source items, projecting them to the target type <typeparamref name="T"/> using the specified projector function.
    /// </summary>
    /// <typeparam name="TSource">The type of the source items to be projected.</typeparam>
    /// <param name="sources">The collection of source items to be included in the report. Must not be <see langword="null"/>.</param>
    /// <param name="projector">The function used to project each source item to the target type <typeparamref name="T"/>. Must not be <see langword="null"/>.</param>
    /// <param name="output">The <see cref="TextWriter"/> to which the report will be written. Must not be <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token to monitor for cancellation requests. Defaults to <see langword="default"/>.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a summary string indicating the number of lines rendered.</returns>
    /// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="sources"/> or <paramref name="projector"/> is <see langword="null"/>.</exception>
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