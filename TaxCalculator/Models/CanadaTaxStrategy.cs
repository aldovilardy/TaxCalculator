using System.Collections.Generic;

namespace TaxCalculator.Models;

public class CanadaTaxStrategy : ITaxStrategy
{
    /// <inheritdoc />
    public List<string> GetRegions() => ["Ontario", "British Columbia", "Quebec", "Alberta"];

    /// <inheritdoc />
    public TaxResult Calculate(decimal income, string region)
    {
        // MOCK LOGIC
        var fedTax = income * 0.15m;
        var provTax = region == "Quebec" ? income * 0.14m : income * 0.05m;
        var cpp = income * 0.05m; // Pension plan

        return new TaxResult
        {
            GrossIncome = income,
            TotalTax = fedTax + provTax + cpp,
            MarginalTaxRate = 20.5,
            Deductions =
                [
                    new() { Name = "Federal Tax", Amount = fedTax },
                    new() { Name = "Provincial Tax", Amount = provTax },
                    new() { Name = "CPP/QPP", Amount = cpp },
                    new() { Name = "EI Premiums", Amount = income * 0.01m }
                ]
        };
    }
}
