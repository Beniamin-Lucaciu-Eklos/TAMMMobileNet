using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    [ValueConversion(typeof(decimal?), typeof(string))]
    public class DecimalToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            decimal? inputValue = value as decimal?;
            string outputValue = inputValue == null ? null : inputValue.Value.ToString(culture);
            return outputValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string inputValue = value as string;
            decimal? outputValue = null;

            if (string.IsNullOrWhiteSpace(inputValue))
                return outputValue;

            decimal parsedDecimal = 0;
            if (decimal.TryParse(inputValue, out parsedDecimal))
                return parsedDecimal;

            return outputValue;
        }
    }

    [ValueConversion(typeof(ushort?), typeof(string))]
    public class UshortToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            ushort? inputValue = value as ushort?;
            string outputValue = inputValue == null ? null : inputValue.Value.ToString(culture);
            return outputValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string inputValue = value as string;
            ushort? outputValue = null;

            if (string.IsNullOrWhiteSpace(inputValue))
                return outputValue;

            ushort parsedUshort = 0;
            if (ushort.TryParse(inputValue, out parsedUshort))
                return parsedUshort;

            return outputValue;
        }
    }
}
