using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows;
using RETIAMM.Common.Extensions;
using System.Globalization;
using System.Windows.Controls;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public class VisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool)
                return ((bool)value) ? Visibility.Visible : Visibility.Collapsed;
            return DependencyProperty.UnsetValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }

    public class BooleanToScrollVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool)
                return ((bool)value) ? ScrollBarVisibility.Visible : ScrollBarVisibility.Hidden;
            return DependencyProperty.UnsetValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }

    public class InvertedVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool)
                return ((bool)value) ? Visibility.Collapsed : Visibility.Visible;
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }

    public class StringToVisibilityConverter : ValueConverter<string, Visibility>
    {
        protected override Visibility Convert(string value, Type targetType, object parameter, CultureInfo culture)
        {
            return !value.IsNullOrWhiteSpace() ? Visibility.Visible : Visibility.Collapsed;
        }

        protected override string ConvertBack(Visibility value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }

    public class StringInvertVisibilityConverter : ValueConverter<string, Visibility>
    {
        protected override Visibility Convert(string value, Type targetType, object parameter, CultureInfo culture)
        {
            return value.IsNullOrWhiteSpace() ? Visibility.Visible : Visibility.Collapsed;
        }

        protected override string ConvertBack(Visibility value, Type targetType, object parameter, CultureInfo culture)
        {

            return null;
        }
    }

    public class MultiBooleanToVisibilityConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            bool value = values.Cast<bool>().Any(item => item);
            return value ? Visibility.Visible : Visibility.Collapsed;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    public class BooleanToOpacityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double opacity = value is bool && (bool)value == true ? 1.0d : 0.0d;
            return opacity;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }
}
