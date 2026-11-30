using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace RETIAMM.MVVM.Wizard
{
    public class StepTemplateConverter : MarkupExtension, IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var viewType = ((IProvideViewType)value).ViewType;
            return new DataTemplate() { VisualTree = new FrameworkElementFactory(viewType) };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new InvalidOperationException(string.Format("{0} can only be used OneWay.", this.GetType().Name));
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }
    }
}