using RETIAMM.Contracts.Devices;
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
    public class DeviceOperationResultForeColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            Color entryColor = Colors.White;
            DeviceOperationResult? statusValue = value as DeviceOperationResult?;
            switch (statusValue)
            {
                case DeviceOperationResult.Successful:
                    entryColor = Colors.White;
                    break;

                case DeviceOperationResult.Unsuccessful:
                    entryColor = Colors.White;
                    break;

                case DeviceOperationResult.Unapplicable:
                    entryColor = Colors.Black;
                    break;

                default:
                    break;
            }

            SolidColorBrush solidColorBrush = new SolidColorBrush(entryColor);
            return solidColorBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class DeviceOperationResultBackColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            Color entryColor = Colors.White;
            DeviceOperationResult? statusValue = value as DeviceOperationResult?;
            switch (statusValue)
            {
                case DeviceOperationResult.Successful:
                    entryColor = ResourcesHelper.AndroidGreenBrush.Color;
                    break;

                case DeviceOperationResult.Unsuccessful:
                    entryColor = ResourcesHelper.DeviceErrorBrush.Color;
                    break;

                case DeviceOperationResult.Unapplicable:
                    entryColor = Colors.Yellow;
                    break;

                default:
                    break;
            }

            SolidColorBrush solidColorBrush = new SolidColorBrush(entryColor);
            return solidColorBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}