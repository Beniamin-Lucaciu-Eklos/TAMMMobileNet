using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public class OneHalfConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double inputValue = System.Convert.ToDouble(value) / 2;

            return inputValue > 0 ? inputValue : DependencyProperty.UnsetValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double targetValue = System.Convert.ToDouble(value);
            return targetValue * 2;
        }
    }
}
