using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Windows.Data;

namespace WpfApp7.Converters
{
    public class CelsiusToFahrenheitConverter : IValueConverter
    {
        // из модели (°C) в TextBox (°F)
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double)
            {
                double c = (double)value;
                return Math.Round(c * 9 / 5 + 32, 1);
            }
            return string.Empty;
        }

        // из TextBox (°F) в модель (°C)
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double f;
            if (value != null && double.TryParse(value.ToString(), NumberStyles.Float, culture, out f))
            {
                return (f - 32) * 5 / 9;
            }
            return Binding.DoNothing;
        }
    }
}