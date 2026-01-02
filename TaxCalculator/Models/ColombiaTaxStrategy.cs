using System.Collections.Generic;

namespace TaxCalculator.Models;

public class ColombiaTaxStrategy : ITaxStrategy
{
    // Colombia doesn't usually use regions for salary tax, so we return a default
    /// <inheritdoc />
    public List<string> GetRegions() => ["Default"];

    /// <inheritdoc />
    public TaxResult Calculate(decimal income, string region)
    {
        // MOCK LOGIC
        var health = income * 0.04m;
        var pension = income * 0.04m;
        var retefuente = income > 50000000 ? income * 0.10m : 0; // Simplified threshold

        return new TaxResult
        {
            GrossIncome = income,
            TotalTax = health + pension + retefuente,
            MarginalTaxRate = 19.0,
            Deductions =
                [
                    new() { Name = "Salud (4%)", Amount = health },
                    new() { Name = "Pensión (4%)", Amount = pension },
                    new() { Name = "Retefuente", Amount = retefuente }
                ]
        };
    }
}
