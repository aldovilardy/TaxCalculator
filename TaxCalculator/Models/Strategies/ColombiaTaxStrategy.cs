using System;
using System.Collections.Generic;
using System.Linq;

namespace TaxCalculator.Models.Strategies;

/// <summary>
/// Tax strategy implementation for Colombia, based on 2026 projections.
/// </summary>
public class ColombiaTaxStrategy : ITaxStrategy
{
    // In Colombia, tax regions are not used for income tax calculations.
    public IReadOnlyList<string> GetRegions() => ["Default"];

    // UVT (Unidad de Valor Tributario) for 2026.
    private const decimal UvtValue = 52374m;

    // 2026 Minimum Wage (Salario Mínimo Mensual Legal Vigente)
    private const decimal Smmlv = 175905m;

    public TaxResult Calculate(decimal annualIncome, string region)
    {
        var monthlyIncome = annualIncome / 12;

        // --- Mandatory Contributions ---
        var healthContribution = monthlyIncome * 0.04m;
        var pensionContribution = monthlyIncome * 0.04m;

        // Solidarity Fund
        decimal solidarityContribution = 0;
        if (monthlyIncome > 4 * Smmlv)
        {
            solidarityContribution = monthlyIncome switch
            {
                > (20 * Smmlv) => monthlyIncome * 0.02m,
                > (19 * Smmlv) => monthlyIncome * 0.018m,
                > (18 * Smmlv) => monthlyIncome * 0.016m,
                > (17 * Smmlv) => monthlyIncome * 0.014m,
                > (16 * Smmlv) => monthlyIncome * 0.012m,
                _ => monthlyIncome * 0.01m
            };
        }

        // --- Income Tax (Retefuente) ---
        var monthlyRetefuente = CalculateMonthlyRetefuente(monthlyIncome, healthContribution, pensionContribution, solidarityContribution);
        var annualRetefuente = monthlyRetefuente * 12;

        var annualHealth = healthContribution * 12;
        var annualPension = pensionContribution * 12;
        var annualSolidarity = solidarityContribution * 12;

        var totalTax = annualRetefuente + annualHealth + annualPension + annualSolidarity;

        var deductions = new List<TaxItem>
        {
            new() { Name = "Salud (4%)", Amount = annualHealth },
            new() { Name = "Pensión (4%)", Amount = annualPension },
            new() { Name = "Retefuente", Amount = annualRetefuente }
        };
        if (annualSolidarity > 0)
        {
            deductions.Add(new TaxItem { Name = "Fondo de Solidaridad", Amount = annualSolidarity });
        }

        return new TaxResult
        {
            GrossIncome = annualIncome,
            TotalTax = totalTax,
            MarginalTaxRate = GetMarginalRate(monthlyIncome),
            Deductions = [.. deductions.OrderBy(d => d.Name)]
        };
    }

    private decimal CalculateMonthlyRetefuente(decimal monthlyIncome, decimal health, decimal pension, decimal solidarity)
    {
        // 1. "Depuración" - Purify the income
        var nonTaxableIncome = health + pension + solidarity;
        var incomeAfterContributions = monthlyIncome - nonTaxableIncome;

        // For simplicity, we are not including optional deductions like dependents, prepaid health, etc.

        // 2. 25% Exempt Rent deduction
        var exemptRentCapMonthly = (790 * UvtValue) / 12;
        var exemptRent = Math.Min(incomeAfterContributions * 0.25m, exemptRentCapMonthly);

        var taxableBaseCop = incomeAfterContributions - exemptRent;
        if (taxableBaseCop <= 0) return 0;

        // 3. Convert to UVT and apply table
        var taxableBaseUvt = taxableBaseCop / UvtValue;

        var taxInUvt = taxableBaseUvt switch
        {
            > 95 and <= 150 => (taxableBaseUvt - 95) * 0.19m,
            > 150 and <= 360 => (taxableBaseUvt - 150) * 0.28m + 10,
            > 360 and <= 640 => (taxableBaseUvt - 360) * 0.33m + 69,
            > 640 and <= 945 => (taxableBaseUvt - 640) * 0.35m + 162,
            > 945 => (taxableBaseUvt - 945) * 0.37m + 268, // Simplified upper end
            _ => 0
        };

        return taxInUvt * UvtValue;
    }

    private double GetMarginalRate(decimal monthlyIncome)
    {
        var taxableBaseUvt = (monthlyIncome * 0.7m) / UvtValue; // Rough estimation
        return taxableBaseUvt switch
        {
            > 95 and <= 150 => 19.0,
            > 150 and <= 360 => 28.0,
            > 360 and <= 640 => 33.0,
            > 640 and <= 945 => 35.0,
            > 945 => 37.0,
            _ => 0
        };
    }
}
