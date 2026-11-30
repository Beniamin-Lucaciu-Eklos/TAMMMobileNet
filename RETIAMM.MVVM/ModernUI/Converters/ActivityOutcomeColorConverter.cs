using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public class ActivityOutcomeColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            Color entryColor = Colors.White;
            ActivityOutcome? statusValue = value as ActivityOutcome?;
            switch (statusValue)
            {
                case ActivityOutcome.Negative:
                    entryColor = ResourcesHelper.DeviceErrorBrush.Color;
                    break;
                case ActivityOutcome.Positive:
                    entryColor = Colors.Green;
                    break;
                default:
                    entryColor = Colors.Yellow;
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