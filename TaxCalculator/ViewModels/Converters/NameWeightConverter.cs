using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace TaxCalculator.ViewModels.Converters;

/// <summary>
/// Converts a name to a font weight. "Salary" is converted to Bold; all other names are converted to Normal.
/// </summary>
public class NameWeightConverter : IValueConverter
{
    public static readonly NameWeightConverter Instance = new();

    /// <summary>
    /// Converts a name to a font weight. "Salary" is converted to Bold; all other names are converted to Normal.
    /// </summary>
    /// <param name="value">The name to convert.</param>
    /// <param name="targetType">The target type of the conversion.</param>
    /// <param name="parameter">The converter parameter.</param>
    /// <param name="culture">The culture information.</param>
    /// <returns>The converted font weight.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        (value as string) == "Salary" ? FontWeight.Bold : FontWeight.Normal;

    /// <inheritdoc/>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}
