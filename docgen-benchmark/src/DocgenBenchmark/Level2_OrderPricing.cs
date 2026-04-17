namespace DocgenBenchmark;

public sealed class OrderLine
{
    public OrderLine(string sku, int quantity, decimal unitPrice)
    {
        Sku = sku;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public string Sku { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }
}

public static class OrderPricing
{
    public const decimal FreeShippingThreshold = 50m;

    private const decimal BulkDiscountPercent = 0.10m;

    public static decimal LineTotal(OrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (line.Quantity <= 0)
        {
            return 0m;
        }

        return checked(line.Quantity * line.UnitPrice);
    }

    public static decimal Subtotal(IReadOnlyCollection<OrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        decimal sum = 0m;
        foreach (var line in lines)
        {
            sum = checked(sum + LineTotal(line));
        }

        return sum;
    }

    public static decimal ApplyBulkDiscount(decimal subtotal, IReadOnlyCollection<OrderLine> lines, int bulkQuantity)
    {
        ArgumentNullException.ThrowIfNull(lines);
        if (bulkQuantity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(bulkQuantity), bulkQuantity, "Must be >= 1.");
        }

        if (subtotal <= 0m)
        {
            return subtotal;
        }

        var anyBulk = false;
        foreach (var line in lines)
        {
            if (line.Quantity >= bulkQuantity)
            {
                anyBulk = true;
                break;
            }
        }

        if (!anyBulk)
        {
            return subtotal;
        }

        return subtotal * (1m - BulkDiscountPercent);
    }

    public static decimal StandardShipping(decimal subtotalAfterDiscount, decimal flatRate)
    {
        if (flatRate < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(flatRate), flatRate, "Must be non-negative.");
        }

        return subtotalAfterDiscount >= FreeShippingThreshold ? 0m : flatRate;
    }

    public static string DescribeSkus(IEnumerable<OrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        var skus = new List<string>();
        foreach (var line in lines)
        {
            skus.Add(TextPrimitives.NormalizeWhitespace(line.Sku));
        }

        return string.Join(", ", skus);
    }
}
