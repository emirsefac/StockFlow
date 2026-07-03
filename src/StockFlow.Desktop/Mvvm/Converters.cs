using System.Globalization;
using System.Windows;
using System.Windows.Data;
using StockFlow.Core.Enums;

namespace StockFlow.Desktop.Mvvm;

/// <summary>MovementType enum -> okunabilir Türkçe metin.</summary>
public class MovementTypeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
        => value is MovementType t
            ? t switch
            {
                MovementType.In => "Giriş",
                MovementType.Out => "Çıkış",
                MovementType.Adjustment => "Düzeltme",
                _ => value.ToString() ?? ""
            }
            : "";

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

/// <summary>bool -> Visibility. Parametre "invert" ise tersine çevirir.</summary>
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
    {
        var flag = value is bool b && b;
        if (parameter as string == "invert") flag = !flag;
        return flag ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => value is Visibility v && v == Visibility.Visible;
}

/// <summary>Null/boş değilse Visible.</summary>
public class NotNullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
        => value is null ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
