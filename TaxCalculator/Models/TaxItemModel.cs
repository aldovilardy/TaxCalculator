namespace TaxCalculator.Models;

/// <summary>
/// Represents a tax item with its name and amount.
/// </summary>
public class TaxItem
{
    /// <summary>
    /// Name of the tax item.
    /// </summary>
    public string Name { get; set; } = default!;

    /// <summary>
    /// Amount of the tax item.
    /// </summary>
    public decimal Amount { get; set; }
}
