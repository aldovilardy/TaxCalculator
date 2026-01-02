using System.Collections.Generic;

namespace TaxCalculator.Models;

/// <summary>
/// Represents the result of a tax calculation.
/// </summary>
public class TaxResult
{
    /// <summary>
    /// Gross income before taxes.
    /// </summary>
    public decimal GrossIncome { get; set; }

    /// <summary>
    /// Total tax amount.
    /// </summary>
    public decimal TotalTax { get; set; }

    /// <summary>
    /// Net pay after taxes.
    /// </summary>
    public decimal NetPay => GrossIncome - TotalTax;

    /// <summary>
    /// List of tax items applied.
    /// </summary>
    public List<TaxItem> Deductions { get; set; } = new List<TaxItem>();

    /// <summary>
    /// Average tax rate as a percentage.
    /// </summary>
    public double AverageTaxRate => GrossIncome == 0 ? 0 : (double)(TotalTax / GrossIncome) * 100;

    /// <summary>
    /// Marginal tax rate as a percentage.
    /// </summary>
    public double MarginalTaxRate { get; set; } // Simplified for demo
}
