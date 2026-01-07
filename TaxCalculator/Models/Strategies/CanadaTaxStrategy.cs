using System;
using System.Collections.Generic;
using System.Linq;

namespace TaxCalculator.Models.Strategies;

/// <summary>
/// Tax strategy implementation for Canada, based on 2026 projections for a single filer.
/// </summary>
public class CanadaTaxStrategy : ITaxStrategy
{
    /// <inheritdoc />
    public IReadOnlyList<string> GetRegions() =>
        [
            "Alberta", "British Columbia", "Manitoba", "New Brunswick", "Newfoundland and Labrador",
            "Nova Scotia", "Ontario", "Prince Edward Island", "Quebec", "Saskatchewan",
            "Yukon", "Northwest Territories", "Nunavut"
        ];

    /// <inheritdoc />
    public TaxResult Calculate(decimal annualIncome, string region)
    {
        var payrollDeductions = CalculatePayrollDeductions(annualIncome, region);
        var (federalTax, provincialTax) = CalculateIncomeTaxes(annualIncome, region, payrollDeductions);
        var totalTax = federalTax.Amount + provincialTax.Amount + payrollDeductions.Sum(d => d.Amount);
        var allDeductions = new List<TaxItem> { federalTax, provincialTax };
        allDeductions.AddRange(payrollDeductions);

        return new()
        {
            GrossIncome = annualIncome,
            TotalTax = totalTax,
            MarginalTaxRate = GetFederalMarginalRate(annualIncome) + GetProvincialMarginalRate(annualIncome, region), // Simplified combination
            Deductions = [.. allDeductions.OrderBy(d => d.Name)]
        };
    }

    /// <summary>
    /// Calculates federal and provincial income taxes based on income, region, and payroll deductions.
    /// </summary>
    /// <param name="income">The annual income.</param>
    /// <param name="region">The province or territory.</param>
    /// <param name="payrollDeductions">The list of payroll deductions.</param>
    /// <returns>A tuple containing the federal and provincial tax items.</returns>
    static private (TaxItem federalTax, TaxItem provincialTax) CalculateIncomeTaxes(decimal income, string region, List<TaxItem> payrollDeductions)
    {
        var taxableIncome = income;
        var provincialTaxableIncome = income;

        // Apply Northern Residents Deduction for territories
        if (region is "Yukon" or "Northwest Territories" or "Nunavut")
        {
            taxableIncome -= 4015; // Basic residency amount
            provincialTaxableIncome -= 4015;
        }

        // --- Federal Tax ---
        var fedTaxBrackets = new[]
        {
            new { Rate = 0.14m, UpTo = 58523m },
            new { Rate = 0.205m, UpTo = 117045m },
            new { Rate = 0.26m, UpTo = 181440m },
            new { Rate = 0.29m, UpTo = 258482m },
            new { Rate = 0.33m, UpTo = decimal.MaxValue }
        };

        var grossFederalTax = CalculateProgressiveTax(taxableIncome, fedTaxBrackets);

        // Federal Credits
        var federalBpaCredit = 16452m * 0.14m; // Basic Personal Amount
        var payrollCreditsFed = payrollDeductions.Sum(d => d.Amount) * 0.14m;
        var netFederalTax = Math.Max(0, grossFederalTax - federalBpaCredit - payrollCreditsFed);

        // Quebec Abatement
        if (region == "Quebec")
            netFederalTax *= (1 - 0.165m);

        // --- Provincial Tax ---
        decimal netProvincialTax = CalculateProvincialTax(provincialTaxableIncome, region, payrollDeductions);

        // Handle Nunavut's Cost of Living Credit (reduces total tax)
        if (region == "Nunavut")
        {
            decimal CoLCredit = provincialTaxableIncome * 0.02m;
            netProvincialTax = Math.Max(0, netProvincialTax - CoLCredit);
        }

        return (
            new() { Name = "Federal Tax", Amount = netFederalTax },
            new() { Name = "Provincial/Territorial Tax", Amount = netProvincialTax });
    }

    /// <summary>
    /// Calculates provincial or territorial tax based on income, region, and payroll deductions.
    /// </summary>
    /// <param name="income">The annual income.</param>
    /// <param name="region">The province or territory.</param>
    /// <param name="payrollDeductions">The list of payroll deductions.</param>
    /// <returns>A TaxItem representing the provincial or territorial tax.</returns>
    private static decimal CalculateProvincialTax(decimal income, string region, List<TaxItem> payrollDeductions)
    {
        var grossProvincialTax = 0m;
        var provincialBpaCredit = 0m;

        // Simplified BPA credit calculation for provinces
        var payrollCreditsProv = payrollDeductions.Sum(d => d.Amount) * 0.05m; // Using a generic 5% rate for credit

        switch (region)
        {
            case "Ontario":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.0505m, UpTo = 53891m },
                    new { Rate = 0.0915m, UpTo = 107000m },
                    new { Rate = 0.1116m, UpTo = decimal.MaxValue } // Simplified
                ]);
                grossProvincialTax += Math.Min(900, income * 0.005m); // Simplified Health Premium
                provincialBpaCredit = 11000m * 0.0505m; // Simplified BPA
                break;
            case "British Columbia":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.0506m, UpTo = 50363m },
                    new { Rate = 0.077m, UpTo = 100000m },
                    new { Rate = 0.105m, UpTo = decimal.MaxValue } // Simplified
                ]);
                provincialBpaCredit = 11000m * 0.0506m;
                break;
            case "Alberta":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.08m, UpTo = 61200m },
                    new { Rate = 0.10m, UpTo = 154000m },
                    new { Rate = 0.12m, UpTo = decimal.MaxValue } // Simplified
                ]);
                provincialBpaCredit = 19369m * 0.08m;
                break;
            case "Quebec":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.14m, UpTo = 54345m },
                    new { Rate = 0.19m, UpTo = 108680m },
                    new { Rate = 0.24m, UpTo = 132245m },
                    new { Rate = 0.2575m, UpTo = decimal.MaxValue }
                ]);
                provincialBpaCredit = 18952m * 0.14m; // Quebec BPA
                payrollCreditsProv = payrollDeductions.Sum(d => d.Amount) * 0.14m;
                break;
            case "Nunavut":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.04m, UpTo = 55801m },
                    new { Rate = 0.07m, UpTo = 111602m },
                    new { Rate = 0.09m, UpTo = 181439m },
                    new { Rate = 0.115m, UpTo = decimal.MaxValue }
                ]);
                break;
            case "Nova Scotia":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.0879m, UpTo = 29590m },
                    new { Rate = 0.1495m, UpTo = 59180m },
                    new { Rate = 0.1667m, UpTo = decimal.MaxValue } // Simplified
                ]);
                provincialBpaCredit = 11581m * 0.0879m;
                break;
            case "Manitoba":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.108m, UpTo = 36133m },
                    new { Rate = 0.1275m, UpTo = decimal.MaxValue } // Simplified
                ]);
                provincialBpaCredit = 9700m * 0.108m;
                break;
            case "Saskatchewan":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.105m, UpTo = 45777m },
                    new { Rate = 0.125m, UpTo = 130000m },
                    new { Rate = 0.145m, UpTo = decimal.MaxValue } // Simplified
                ]);
                provincialBpaCredit = 10000m * 0.105m;
                break;
            case "New Brunswick":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.0968m, UpTo = 43835m },
                    new { Rate = 0.1482m, UpTo = decimal.MaxValue } // Simplified
                ]);
                provincialBpaCredit = 11225m * 0.0968m;
                break;
            case "Newfoundland and Labrador":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.087m, UpTo = 39259m },
                    new { Rate = 0.145m, UpTo = decimal.MaxValue } // Simplified
                ]);
                provincialBpaCredit = 12259m * 0.087m;
                break;
            case "Prince Edward Island":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.098m, UpTo = 31984m },
                    new { Rate = 0.138m, UpTo = decimal.MaxValue } // Simplified
                ]);
                provincialBpaCredit = 11000m * 0.098m;
                break;
            case "Yukon":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.064m, UpTo = 49000m },
                    new { Rate = 0.09m, UpTo = decimal.MaxValue } // Simplified
                ]);
                provincialBpaCredit = 10000m * 0.064m;
                break;
            case "Northwest Territories":
                grossProvincialTax = CalculateProgressiveTax(income,
                [
                    new { Rate = 0.059m, UpTo = 44740m },
                    new { Rate = 0.086m, UpTo = decimal.MaxValue } // Simplified
                ]);
                provincialBpaCredit = 11297m * 0.059m;
                break;
            default:
                grossProvincialTax = income * 0.10m; // Fallback
                break;
        }

        return Math.Max(0, grossProvincialTax - provincialBpaCredit - payrollCreditsProv);
    }

    /// <summary>
    /// Calculates payroll deductions (CPP/QPP and EI) based on income and region.
    /// </summary>
    /// <param name="income">The income of the individual.</param>
    /// <param name="region">The region where the individual resides.</param>
    /// <returns>A list of tax items representing the payroll deductions.</returns>
    private static List<TaxItem> CalculatePayrollDeductions(decimal income, string region)
    {
        if (region == "Quebec")
        {
            // QPP
            var qppContribution = 0m;
            if (income > 3500m)
            {
                var tier1Base = Math.Min(income, 74600m) - 3500m;
                qppContribution += tier1Base * 0.0630m;

                if (income > 74600m)
                {
                    var tier2Base = Math.Min(income, 85000m) - 74600m;
                    qppContribution += tier2Base * 0.04m;
                }
            }

            // QPIP
            var qpipContribution = Math.Min(income, 103000m) * 0.0043m;

            return
            [
                new TaxItem { Name = "QPP", Amount = qppContribution },
                new TaxItem { Name = "QPIP", Amount = qpipContribution },
                new TaxItem { Name = "EI", Amount = Math.Min(income, 68900m) * 0.0130m },
            ];
        }

        // CPP
        decimal cppContribution = 0;
        if (income > 3500m)
        {
            decimal tier1Base = Math.Min(income, 74600m) - 3500m;
            cppContribution += tier1Base * 0.0595m;
            if (income > 74600m)
            {
                decimal tier2Base = Math.Min(income, 85000m) - 74600m;
                cppContribution += tier2Base * 0.04m;
            }
        }
        cppContribution = Math.Min(cppContribution, 4646.45m);

        // EI
        var eiContribution = Math.Min(income, 68900m) * 0.0163m;
        eiContribution = Math.Min(eiContribution, 1123.07m);

        return
            [
                new TaxItem { Name = "CPP", Amount = cppContribution },
                new TaxItem { Name = "EI", Amount = eiContribution },
            ];

    }

    private static decimal CalculateProgressiveTax(decimal income, IEnumerable<dynamic> brackets)
    {
        var tax = 0m;
        var lastTierUpper = 0m;

        foreach (var bracket in brackets)
        {
            if (income > lastTierUpper)
                tax += Math.Min(bracket.UpTo - lastTierUpper, income - lastTierUpper) * bracket.Rate;

            lastTierUpper = bracket.UpTo;
        }

        return tax;
    }

    private static double GetFederalMarginalRate(decimal income) =>
        income switch
        {
            <= 58523 => 14.0,
            <= 117045 => 20.5,
            <= 181440 => 26.0,
            <= 258482 => 29.0,
            _ => 33.0
        };

    private static double GetProvincialMarginalRate(decimal income, string region) =>
        region switch
        {
            "Ontario" => (double)(income <= 53891 ? 5.05 : 9.15),
            "Quebec" => (double)(income <= 54345 ? 14.0 : 19.0),
            "Nunavut" => (double)(income <= 55801 ? 4.0 : 7.0),
            "British Columbia" => (double)(income <= 50363 ? 5.06 : 7.7),
            "Alberta" => (double)(income <= 61200 ? 8.0 : 10.0),
            "Saskatchewan" => (double)(income <= 47882 ? 10.5 : 12.0),
            _ => 10.0,
        };
}
