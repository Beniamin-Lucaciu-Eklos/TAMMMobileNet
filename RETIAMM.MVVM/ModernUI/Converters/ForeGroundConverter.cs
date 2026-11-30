using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows;
using RETIAMM.MVVM.Helpers;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public class ForegroundColorFromBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            Color foregroundColor = Colors.Black;

            SolidColorBrush backGroundBrush = value as SolidColorBrush;
            if (backGroundBrush != null && (backGroundBrush.Color == ResourcesHelper.DeviceErrorBrush.Color || backGroundBrush.Color == Colors.Green))
                foregroundColor = Colors.White;

            return new SolidColorBrush(foregroundColor);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
