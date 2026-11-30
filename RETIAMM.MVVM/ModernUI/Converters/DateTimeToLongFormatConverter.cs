using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Threading;
using System.Globalization;
using RETIAMM.Common.Extensions;

namespace RETIAMM.MVVM.ModernUI.Converters
{    
    public class DateTimeToLongFormatConverter : IValueConverter
    {
        private static readonly string FullDateTimeExPattern = "dddd dd MMMM yyyy HH:mm:ss";

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            DateTime? inputValue = value as DateTime?;
            return inputValue == null ? null : inputValue.Value.ToString(FullDateTimeExPattern, Thread.CurrentThread.CurrentUICulture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class DateTimeToCustomFormatConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            DateTime? inputValue = value as DateTime?;
            return inputValue == null ? null : inputValue.Value.ToString(DateTimeExtensions.FullDateTimeFormatString, Thread.CurrentThread.CurrentUICulture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
