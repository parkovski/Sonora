using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using System.Globalization;

namespace Sonora.Converters;

public class BoolToBrushConverter : IValueConverter {
    public IBrush? TrueColor { get; set; }
    public IBrush? FalseColor { get; set; }

    public object? Convert(object? value, Type targetType, object? parameter,
                           CultureInfo culture) {
        if (value == null || targetType != typeof(IBrush)) {
            return new BindingNotification(
                new InvalidCastException(),
                BindingErrorType.Error
            );
        }

        var color = (bool)value ? TrueColor : FalseColor;

        if (color is null) {
            color = GetResource<IBrush>("TextControlForeground");
        }

        return color;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter,
                               CultureInfo culture) {
        if (value == TrueColor) {
            return true;
        } else if (value == FalseColor) {
            return false;
        }
        return new BindingNotification(
            new ArgumentException("Value did not match color", nameof(value)),
            BindingErrorType.Error
        );
    }
}
