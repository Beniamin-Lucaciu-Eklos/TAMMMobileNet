using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Globalization;
using System.Windows;
using RETIAMM.Common.Extensions;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public class SecondsToYearsAndMonthsAndHoursConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            long? seconds = value as long?;
            if (seconds == null)
                return string.Empty;
            try
            {
                DateTime dtExpiration = DateTime.Today.Add(TimeSpan.FromSeconds(seconds.Value));
                return dtExpiration.ToYearsAndMonthsAndDaysAndHoursSince(DateTime.Today);
            }
            catch
            {
                return string.Empty;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }
}
