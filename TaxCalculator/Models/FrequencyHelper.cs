namespace TaxCalculator.Models;

/// <summary>
/// Helper class for frequency conversions.
/// </summary>
public static class FrequencyHelper
{
    /// <summary>
    /// Converts an annual value to the specified target frequency.
    /// </summary>
    /// <param name="annualValue">The annual value to convert.</param>
    /// <param name="targetFrequency">The target frequency to convert to.</param>
    /// <returns>The converted value in the target frequency.</returns>
    public static decimal ConvertFromAnnual(decimal annualValue, Frequency targetFrequency) =>
        // Standard work year assumptions
        targetFrequency switch
        {
            Frequency.Annual => annualValue,
            Frequency.Month => annualValue / 12m,
            Frequency.Biweekly => annualValue / 26m,
            Frequency.Weekly => annualValue / 52m,
            Frequency.Day => annualValue / 260m, // Assuming 5-day work week
            Frequency.Hour => annualValue / 2080m, // Assuming 40-hour work week
            _ => annualValue
        };
}
