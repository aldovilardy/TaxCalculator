using System.Collections.Generic;

namespace TaxCalculator.Models;

public class UsaTaxStrategy : ITaxStrategy
{
    /// <inheritdoc />
    public List<string> GetRegions() => ["New York", "California", "Texas", "Florida"];

    /// <inheritdoc />
    public TaxResult Calculate(decimal income, string region)
    {
        // MOCK LOGIC: Simplified progressive tax
        var fedTax = income * 0.12m;
        var stateTax = region == "New York" ? income * 0.05m : income * 0.02m;
        var fica = income * 0.0765m; // SS + Medicare

        return new TaxResult
        {
            GrossIncome = income,
            TotalTax = fedTax + stateTax + fica,
            MarginalTaxRate = 22.0,
            Deductions =
                [
                    new() { Name = "Federal Income Tax", Amount = fedTax },
                    new() { Name = "State Income Tax", Amount = stateTax },
                    new() { Name = "Social Security", Amount = income * 0.062m },
                    new() { Name = "Medicare", Amount = income * 0.0145m }
                ]
        };
    }
}
