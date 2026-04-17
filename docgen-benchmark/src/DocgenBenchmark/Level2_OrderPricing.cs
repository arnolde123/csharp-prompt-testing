namespace DocgenBenchmark;

/// <summary>
/// Represents a line item in an order, containing information about the product and its quantity.
/// </summary>
public sealed class OrderLine
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OrderLine"/> class.
    /// </summary>
    /// <param name="sku">The stock keeping unit identifier for the product.</param>
    /// <param name="quantity">The quantity of the product ordered.</param>
    /// <param name="unitPrice">The price per unit of the product.</param>
    public OrderLine(string sku, int quantity, decimal unitPrice)
    {
        Sku = sku;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    /// <summary>
    /// Gets the stock keeping unit identifier for the product.
    /// </summary>
    public string Sku { get; }

    /// <summary>
    /// Gets the quantity of the product ordered.
    /// </summary>
    public int Quantity { get; }

    /// <summary>
    /// Gets the price per unit of the product.
    /// </summary>
    public decimal UnitPrice { get; }
}

/// <summary>
/// Provides methods for calculating order pricing, including line totals, subtotals, discounts, and shipping costs.
/// </summary>
public static class OrderPricing
{
    /// <summary>
    /// The threshold for free shipping.
    /// </summary>
    public const decimal FreeShippingThreshold = 50m;

    private const decimal BulkDiscountPercent = 0.10m;

    /// <summary>
    /// Calculates the total price for a given order line.
    /// </summary>
    /// <param name="line">The order line to calculate the total for.</param>
    /// <returns>The total price for the order line.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="line"/> is null.</exception>
    public static decimal LineTotal(OrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);

        if (line.Quantity <= 0)
        {
            return 0m;
        }

        return checked(line.Quantity * line.UnitPrice);
    }

    /// <summary>
    /// Calculates the subtotal for a collection of order lines.
    /// </summary>
    /// <param name="lines">The collection of order lines to calculate the subtotal for.</param>
    /// <returns>The subtotal for the order lines.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="lines"/> is null.</exception>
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

    /// <summary>
    /// Applies a bulk discount to the subtotal if any order line meets the bulk quantity requirement.
    /// </summary>
    /// <param name="subtotal">The original subtotal before discount.</param>
    /// <param name="lines">The collection of order lines to check for bulk discounts.</param>
    /// <param name="bulkQuantity">The minimum quantity required to qualify for the bulk discount.</param>
    /// <returns>The subtotal after applying the bulk discount, if applicable.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="lines"/> is null.</exception>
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

    /// <summary>
    /// Calculates the shipping cost based on the subtotal after discounts and a flat rate.
    /// </summary>
    /// <param name="subtotalAfterDiscount">The subtotal after any discounts have been applied.</param>
    /// <param name="flatRate">The flat rate for shipping.</param>
    /// <returns>The shipping cost, which may be zero if the subtotal exceeds the free shipping threshold.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="flatRate"/> is negative.</exception>
    public static decimal StandardShipping(decimal subtotalAfterDiscount, decimal flatRate)
    {
        if (flatRate < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(flatRate), flatRate, "Must be non-negative.");
        }

        return subtotalAfterDiscount >= FreeShippingThreshold ? 0m : flatRate;
    }

    /// <summary>
    /// Describes the SKUs of the order lines in a formatted string.
    /// </summary>
    /// <param name="lines">The collection of order lines to describe.</param>
    /// <returns>A string containing the SKUs of the order lines, separated by commas.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="lines"/> is null.</exception>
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