using RETIAMM.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using RETIAMM.Resources.Contracts;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public class ValueDescriptionWithUnitMeasureConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            IValueInfo vi = value as IValueInfo;
            string unitMeasureDescription = ResourcesHelper.GetLocalizedDBDescription(vi.UnitMeasure);
            string description = string.Format((string)parameter, unitMeasureDescription);
            return description;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
