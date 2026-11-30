using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows;
using System.Globalization;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public class RequestStatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Color yellow = Color.FromRgb(247, 255, 138);
            Color entryColor = Colors.White;
            RequestStatusValues? statusValue = value as RequestStatusValues?;
            switch (statusValue)
            {
                case RequestStatusValues.OEStatusNew:
                    entryColor = Color.FromRgb(0x7D, 0xBC, 0x0);
                    break;
                case RequestStatusValues.OEStatusProcessing:
                    entryColor = Color.FromRgb(0xFF, 0xF0, 0x0);
                    break;
                case RequestStatusValues.OEStatusCompleted:
                    entryColor = Colors.LightGreen;
                    break;
                case RequestStatusValues.OEStatusSent:
                    entryColor = Colors.DarkGray;
                    break;
                case RequestStatusValues.OEStatusAbandoned:
                    entryColor = Colors.Brown;
                    break;
                case RequestStatusValues.OEStatusA:
                    entryColor = Colors.Chocolate;
                    break;
                default:
                    entryColor = Colors.Gray;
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
