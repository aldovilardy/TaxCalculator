using System.Collections.Generic;

namespace TaxCalculator.Models.Strategies;

/// <summary>
/// Defines a strategy pattern for calculating taxes based on region.
/// </summary>
public interface ITaxStrategy
{
    /// <summary>
    /// Calculates the tax based on annual income and region.
    /// </summary>
    /// <param name="annualIncome">The annual income of the individual.</param>
    /// <param name="region">The region for which the tax is to be calculated.</param>
    /// <returns>A TaxResult object containing the tax calculation results.</returns>
    TaxResult Calculate(decimal annualIncome, string region);

    /// <summary>
    /// Gets the list of supported regions for tax calculation.
    /// </summary>
    /// <returns>A list of strings representing the supported regions.</returns>
    IReadOnlyList<string> GetRegions();
}
