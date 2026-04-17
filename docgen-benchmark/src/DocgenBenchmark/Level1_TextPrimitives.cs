namespace DocgenBenchmark;

public static class TextPrimitives
{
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

    public static decimal? TryParseInvariantDecimal(ReadOnlySpan<char> text)
    {
        return decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var value)
            ? value
            : null;
    }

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
