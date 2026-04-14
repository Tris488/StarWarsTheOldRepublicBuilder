using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SwtorCharBuilder.Converters;

public class RarityToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return (value as string) switch
        {
            "Standard"  => Brushes.WhiteSmoke,
            "Premium"   => Brushes.LimeGreen,
            "Prototype" => Brushes.DodgerBlue,
            "Artifact"  => Brushes.Goldenrod,
            "Legendary" => Brushes.MediumPurple,
            _           => Brushes.Gray,
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
