using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Contracts.Security;
using System.Globalization;
using RETIAMM.Common.Helpers;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public class WebServiceStatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Color entryColor = Colors.White;
            WebServiceStatus? statusValue = value as WebServiceStatus?;
            switch (statusValue)
            {
                case WebServiceStatus.Online:
                    entryColor = Colors.Green;
                    break;
                case WebServiceStatus.Offline:
                    entryColor = ResourcesHelper.DeviceErrorBrush.Color;
                    break;
            }

            SolidColorBrush solidColorBrush = new SolidColorBrush(entryColor);
            return solidColorBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class WebServiceStatusStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string result = string.Empty;
            WebServiceStatus? statusValue = value as WebServiceStatus?;
            switch (statusValue)
            {
                case WebServiceStatus.Online:
                    result = ResourcesHelper.FindResourceString("WebServiceStatus_Online");
                    break;
                case WebServiceStatus.Offline:
                    result = ResourcesHelper.FindResourceString("WebServiceStatus_Offline");
                    break;
            }

            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }
}
