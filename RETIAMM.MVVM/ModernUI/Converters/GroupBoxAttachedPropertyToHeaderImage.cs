using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows;
using System.Windows.Media;
using RETIAMM.MVVM.ModernUI.Controls.Helpers;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public class GroupBoxAttachedPropertyToHeaderImage : IValueConverter
    {
        private static GroupBoxAttachedPropertyToHeaderImage _instance;

        // Explicit static constructor to tell C# compiler
        // not to mark type as beforefieldinit
        static GroupBoxAttachedPropertyToHeaderImage()
        {
        }

        private GroupBoxAttachedPropertyToHeaderImage()
        {
        }

        public static GroupBoxAttachedPropertyToHeaderImage Instance
        {
            get { return _instance ?? (_instance = new GroupBoxAttachedPropertyToHeaderImage()); }
        }

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            FrameworkElement groupBox = value as FrameworkElement;
            if (groupBox != null)
                return groupBox.GetValue(GroupBoxHelper.HeaderImageProperty) as ImageSource;

            return DependencyProperty.UnsetValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return DependencyProperty.UnsetValue; throw new NotImplementedException();
        }
    }
}
