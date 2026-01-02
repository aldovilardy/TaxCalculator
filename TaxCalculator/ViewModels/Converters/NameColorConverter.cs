using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace TaxCalculator.ViewModels.Converters;

/// <summary>
/// Converts a name to a color brush. "Salary" is converted to black; all other names are converted to a gray color.
/// </summary>
public class NameColorConverter : IValueConverter
{    
    public static readonly NameColorConverter Instance = new();

    /// <summary>
    /// Converts a name to a color brush. "Salary" is converted to black; all other names are converted to a gray color.
    /// </summary>
    /// <param name="value">The name to convert.</param>
    /// <param name="targetType">The target type of the conversion.</param>
    /// <param name="parameter">The converter parameter.</param>
    /// <param name="culture">The culture information.</param>
    /// <returns>The converted color brush.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        (value as string) == "Salary" ? Brushes.Black : SolidColorBrush.Parse("#555");

    /// <inheritdoc/>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}
