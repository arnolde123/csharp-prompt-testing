namespace DocgenBenchmark;

/// <summary>
/// Provides utility methods for manipulating text and performing common operations on strings.
/// </summary>
public static class TextPrimitives
{
    /// <summary>
    /// Normalizes whitespace in the given input string by replacing consecutive whitespace characters
    /// with a single space and trimming leading and trailing whitespace.
    /// </summary>
    /// <param name="input">The input string to normalize. Can be null.</param>
    /// <returns>A normalized string with single spaces between words and no leading or trailing whitespace.</returns>
    public static string NormalizeWhitespace(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var span = input.AsSpan();
        Span<char> buffer = stackalloc char[span.Length];
        var write = 0;
        var inRun = false;

        foreach (var ch in span)
        {
            if (char.IsWhiteSpace(ch))
            {
                if (!inRun && write > 0)
                {
                    buffer[write++] = ' ';
                    inRun = true;
                }
            }
            else
            {
                buffer[write++] = ch;
                inRun = false;
            }
        }

        if (write > 0 && buffer[write - 1] == ' ')
        {
            write--;
        }

        return new string(buffer[..write]);
    }

    /// <summary>
    /// Tries to parse a decimal value from the given text using invariant culture.
    /// </summary>
    /// <param name="text">The text to parse as a decimal.</param>
    /// <returns>
    /// The parsed decimal value if successful; otherwise, null.
    /// </returns>
    public static decimal? TryParseInvariantDecimal(ReadOnlySpan<char> text)
    {
        return decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var value)
            ? value
            : null;
    }

    /// <summary>
    /// Clamps a given integer value to a specified range defined by minimum and maximum values.
    /// </summary>
    /// <param name="value">The integer value to clamp.</param>
    /// <param name="min">The minimum allowable value.</param>
    /// <param name="max">The maximum allowable value.</param>
    /// <returns>
    /// The clamped value, which will be equal to min if the original value is less than min,
    /// equal to max if the original value is greater than max, or the original value if it is within the range.
    /// </returns>
    public static int Clamp(int value, int min, int max)
    {
        if (min > max)
        {
            (min, max) = (max, min);
        }

        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }
}