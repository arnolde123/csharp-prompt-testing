namespace DocgenBenchmark;

public static class TextPrimitives
{
    /// <summary>
    /// Normalizes whitespace in the specified string by replacing consecutive whitespace characters with a single space.
    /// </summary>
    /// <param name="input">The input string to normalize. Can be <see langword="null"/> or empty.</param>
    /// <returns>A string with normalized whitespace, or an empty string if the input is <see langword="null"/> or consists only of whitespace.</returns>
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
    /// Tries to parse a decimal value from the specified span of characters using invariant culture formatting.
    /// </summary>
    /// <param name="text">The span of characters representing the decimal value. Must not be empty.</param>
    /// <returns>The parsed decimal value, or <see langword="null"/> if parsing fails.</returns>
    public static decimal? TryParseInvariantDecimal(ReadOnlySpan<char> text)
    {
        return decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var value)
            ? value
            : null;
    }

    /// <summary>
    /// Clamps a specified value between a minimum and maximum value.
    /// </summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The minimum allowable value.</param>
    /// <param name="max">The maximum allowable value.</param>
    /// <returns>The clamped value, which is guaranteed to be between <paramref name="min"/> and <paramref name="max"/>.</returns>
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