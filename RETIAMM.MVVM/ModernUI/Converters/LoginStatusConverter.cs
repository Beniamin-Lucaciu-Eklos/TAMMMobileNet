using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows;
using System.Windows.Media;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Contracts.Security;
using RETIAMM.Common.Helpers;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public class LoginStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            LoginOutcomesExtended? loginResult = value as LoginOutcomesExtended?;
            return loginResult == null ? DependencyProperty.UnsetValue : loginResult == LoginOutcomesExtended.Success ? new SolidColorBrush(Colors.Green)
                : ResourcesHelper.DeviceErrorBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class LoginStatusContentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            LoginOutcomesExtended? loginResult = value as LoginOutcomesExtended?;

            return loginResult == null ? null : ResourcesHelper.FindResourceString(string.Format("{0}_{1}", typeof(LoginOutcomesExtended).Name, value.ToString()));
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
