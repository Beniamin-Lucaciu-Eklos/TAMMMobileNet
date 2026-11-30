using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Contracts.Security;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public class DeviceKeysColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            Color entryColor = Colors.White;
            DeviceKeysOrigin origin = value as DeviceKeysOrigin? ?? DeviceKeysOrigin.None;
            switch (origin)
            {
                case DeviceKeysOrigin.None:
                    entryColor = Colors.Green;
                    break;

                default:
                    entryColor = ResourcesHelper.DeviceErrorBrush.Color;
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

    public class DeviceKeysStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string result;
            DeviceKeysOrigin? origin = value as DeviceKeysOrigin?;
            switch (origin)
            {
                case DeviceKeysOrigin.Imported:
                    result = ResourcesHelper.FindResourceString("DeviceKeysImported");
                    break;

                case DeviceKeysOrigin.Downloaded:
                    result = ResourcesHelper.FindResourceString("DeviceKeysDownloaded");
                    break;

                case DeviceKeysOrigin.Default:
                    result = ResourcesHelper.FindResourceString("DeviceKeysDefault");
                    break;

                default:
                    result = ResourcesHelper.FindResourceString("DeviceKeysNone");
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