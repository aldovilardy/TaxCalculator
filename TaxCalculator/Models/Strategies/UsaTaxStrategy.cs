using System;
using System.Collections.Generic;
using System.Linq;

namespace TaxCalculator.Models.Strategies;

/// <summary>
/// Tax strategy implementation for the USA, assuming a single filer status.
/// </summary>
public class UsaTaxStrategy : ITaxStrategy
{
    /// <inheritdoc />
    public IReadOnlyList<string> GetRegions() =>
        [
        "Alabama", "Alaska", "Arizona", "Arkansas", "California", "Colorado", "Connecticut", "Delaware", "Florida",
        "Georgia", "Hawaii", "Idaho", "Illinois", "Indiana", "Iowa", "Kansas", "Kentucky", "Louisiana", "Maine",
        "Maryland", "Massachusetts", "Michigan", "Minnesota", "Mississippi", "Missouri", "Montana", "Nebraska",
        "Nevada", "New Hampshire", "New Jersey", "New Mexico", "New York", "North Carolina", "North Dakota",
        "Ohio", "Oklahoma", "Oregon", "Pennsylvania", "Rhode Island", "South Carolina", "South Dakota",
        "Tennessee", "Texas", "Utah", "Vermont", "Virginia", "Washington", "West Virginia", "Wisconsin", "Wyoming"
        ];

    /// <inheritdoc />
    public TaxResult Calculate(decimal income, string region)
    {
        var federalTax = CalculateFederalTax(income);
        var (socialSecurity, medicare, additionalMedicare, total) = CalculateFicaTaxes(income);
        var stateTax = CalculateStateTax(income, region);
        var totalTax = federalTax.Amount + total + stateTax.Amount;

        var deductions = new List<TaxItem>
        {
            federalTax,
            stateTax,
            socialSecurity,
            medicare
        };

        if (additionalMedicare.Amount > 0)
            deductions.Add(additionalMedicare);

        return new TaxResult
        {
            GrossIncome = income,
            TotalTax = totalTax,
            MarginalTaxRate = GetFederalMarginalRate(income), // Simplified, shows federal marginal rate
            Deductions = [.. deductions.OrderBy(d => d.Name)]
        };
    }

    /// <summary>
    /// Calculates federal income tax based on 2023 single filer brackets.
    /// </summary>
    /// <param name="income">The taxable income.</param>
    /// <returns>A TaxItem representing the federal tax.</returns>
    private static TaxItem CalculateFederalTax(decimal income)
    {
        const decimal StandardDeduction = 16100m;

        var taxableIncome = Math.Max(0, income - StandardDeduction);

        var brackets = new[]
        {
            new { Rate = 0.10m, UpTo = 12400m },
            new { Rate = 0.12m, UpTo = 50400m },
            new { Rate = 0.22m, UpTo = 105700m },
            new { Rate = 0.24m, UpTo = 201775m },
            new { Rate = 0.32m, UpTo = 256225m },
            new { Rate = 0.35m, UpTo = 640600m },
            new { Rate = 0.37m, UpTo = decimal.MaxValue }
        };

        var tax = 0m;
        var previousLimit = 0m;

        foreach (var bracket in brackets)
        {
            if (taxableIncome > previousLimit)
                tax += Math.Min(taxableIncome - previousLimit, bracket.UpTo - previousLimit) * bracket.Rate;

            previousLimit = bracket.UpTo;
        }

        return new TaxItem { Name = "Federal Income Tax", Amount = tax };
    }

    /// <summary>
    /// Calculates FICA taxes: Social Security and Medicare.
    /// </summary>
    /// <param name="income">The taxable income.</param>
    /// <returns>A tuple containing the FICA tax items and the total FICA tax.</returns>
    private static (TaxItem socialSecurity, TaxItem medicare, TaxItem additionalMedicare, decimal total) CalculateFicaTaxes(decimal income)
    {
        const decimal SsLimit = 184500m;
        const decimal SsRate = 0.062m;
        const decimal MedicareRate = 0.0145m;
        const decimal AdditionalMedicareThreshold = 200000m;
        const decimal AdditionalMedicareRate = 0.009m;

        var socialSecurityTaxable = Math.Min(income, SsLimit);
        var ssTax = socialSecurityTaxable * SsRate;
        var medicareTax = income * MedicareRate;

        decimal additionalMedicareTax = income > AdditionalMedicareThreshold
            ? (income - AdditionalMedicareThreshold) * AdditionalMedicareRate
            : 0;

        return (
            new TaxItem { Name = "Social Security", Amount = ssTax },
            new TaxItem { Name = "Medicare", Amount = medicareTax },
            new TaxItem { Name = "Additional Medicare", Amount = additionalMedicareTax },
            ssTax + medicareTax + additionalMedicareTax
        );
    }

    /// <summary>
    /// Calculates state income tax based on simplified rates for demonstration.
    /// </summary>
    /// <param name="income">The taxable income.</param>
    /// <param name="region">The state or region for tax calculation.</param>
    /// <returns>A TaxItem representing the state income tax.</returns>
    private static TaxItem CalculateStateTax(decimal income, string region) =>
        new()
        {
            Name = "State Income Tax",
            Amount = region switch
            {
                // No income tax states
                "Alaska" or "Florida" or "Nevada" or "New Hampshire" or "South Dakota" or "Tennessee" or "Texas" or "Washington" or "Wyoming" => 0,
                // Flat tax states (with simplified 2026 rates)
                "Colorado" => income * 0.044m,
                "Illinois" => income * 0.0495m,
                "Indiana" => income * 0.0315m,
                "Kentucky" => income * 0.045m,
                "Massachusetts" => income * 0.05m,
                "Michigan" => income * 0.0425m,
                "North Carolina" => income * 0.045m,
                "Pennsylvania" => income * 0.0307m,
                "Utah" => income * 0.0485m,
                // Progressive tax states (simplified)
                "California" => income * 0.093m,// Simplified, actual is highly progressive
                "New York" => income * 0.0685m,// Simplified
                "Hawaii" => income * 0.0825m,// Simplified
                                             // Default mock for other states
                _ => income * 0.04m,// Generic rate for other states
            }
        };

    /// <summary>
    /// Gets the federal marginal tax rate based on income.
    /// </summary>
    /// <param name="income">The taxable income.</param>
    /// <returns>The federal marginal tax rate.</returns>
    private static double GetFederalMarginalRate(decimal income) =>
        Math.Max(0, income - 16100m) switch
        {
            <= 12400 => 10.0,
            <= 50400 => 12.0,
            <= 105700 => 22.0,
            <= 201775 => 24.0,
            <= 256225 => 32.0,
            <= 640600 => 35.0,
            _ => 37.0
        };
}