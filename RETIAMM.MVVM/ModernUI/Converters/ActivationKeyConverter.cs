using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Helpers;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    [ValueConversion(typeof(bool?), typeof(SolidColorBrush))]
    public class ActivationKeyColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            Color activationKeyColor = ResourcesHelper.DeviceErrorBrush.Color;
            bool? isActivationKeyValid = value as bool?;
            if (isActivationKeyValid == true)
                activationKeyColor = Colors.Green;

            return new SolidColorBrush(activationKeyColor);
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }

    [ValueConversion(typeof(bool?), typeof(string))]
    public class ActivationKeyStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string keyActivationMessage = ResourcesHelper.FindResourceString("TSMActivationMissing");
            bool? isActivationKeyValid = value as bool?;
            if (isActivationKeyValid == true)
                keyActivationMessage = ResourcesHelper.FindResourceString("TSMActivationPresent");

            return keyActivationMessage;
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }
}
