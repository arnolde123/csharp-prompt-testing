namespace DocgenBenchmark;

public sealed class OrderLine
{
    /// <summary>Initializes a new instance of the <see cref="OrderLine"/> class.</summary>
    /// <param name="sku">The stock keeping unit identifier for the order line.</param>
    /// <param name="quantity">The quantity of the item ordered. Must be greater than zero.</param>
    /// <param name="unitPrice">The price per unit of the item ordered. Must be non-negative.</param>
    public OrderLine(string sku, int quantity, decimal unitPrice)
    {
        Sku = sku;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    /// <summary>Gets the stock keeping unit identifier for the order line.</summary>
    public string Sku { get; }

    /// <summary>Gets the quantity of the item ordered.</summary>
    /// <value>Must be greater than zero.</value>
    public int Quantity { get; }

    /// <summary>Gets the price per unit of the item ordered.</summary>
    /// <value>Must be non-negative.</value>
    public decimal UnitPrice { get; }
}

public static class OrderPricing
{
    /// <summary>Represents the threshold for free shipping.</summary>
    public const decimal FreeShippingThreshold = 50m;

    private const decimal BulkDiscountPercent = 0.10m;

    /// <summary>Calculates the total price for a given order line.</summary>
    /// <param name="line">The order line to calculate the total for. Must not be <see langword="null"/>.</param>
    /// <returns>The total price for the order line, or 0 if the quantity is less than or equal to zero.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="line"/> is <see langword="null"/>.</exception>
    public static decimal LineTotal(OrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (line.Quantity <= 0)
        {
            return 0m;
        }

        return checked(line.Quantity * line.UnitPrice);
    }

    /// <summary>Calculates the subtotal for a collection of order lines.</summary>
    /// <param name="lines">The collection of order lines to calculate the subtotal for. Must not be <see langword="null"/>.</param>
    /// <returns>The subtotal of the order lines.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="lines"/> is <see langword="null"/>.</exception>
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

    /// <summary>Applies a bulk discount to the subtotal if applicable.</summary>
    /// <param name="subtotal">The original subtotal before discount. Must be non-negative.</param>
    /// <param name="lines">The collection of order lines to check for bulk quantities. Must not be <see langword="null"/>.</param>
    /// <param name="bulkQuantity">The minimum quantity required for a bulk discount. Must be greater than or equal to 1.</param>
    /// <returns>The subtotal after applying the bulk discount, or the original subtotal if no discount applies.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="lines"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="bulkQuantity"/> is less than 1.</exception>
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

    /// <summary>Calculates the standard shipping cost based on the subtotal after discount.</summary>
    /// <param name="subtotalAfterDiscount">The subtotal after any discounts have been applied. Must be non-negative.</param>
    /// <param name="flatRate">The flat rate for shipping. Must be non-negative.</param>
    /// <returns>The shipping cost, which is zero if the subtotal meets the free shipping threshold.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="flatRate"/> is negative.</exception>
    public static decimal StandardShipping(decimal subtotalAfterDiscount, decimal flatRate)
    {
        if (flatRate < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(flatRate), flatRate, "Must be non-negative.");
        }

        return subtotalAfterDiscount >= FreeShippingThreshold ? 0m : flatRate;
    }

    /// <summary>Describes the stock keeping unit identifiers for a collection of order lines.</summary>
    /// <param name="lines">The collection of order lines to describe. Must not be <see langword="null"/>.</param>
    /// <returns>A comma-separated string of stock keeping unit identifiers.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="lines"/> is <see langword="null"/>.</exception>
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