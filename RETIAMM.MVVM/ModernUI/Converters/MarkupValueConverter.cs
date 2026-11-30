using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Markup;
using System.Windows.Data;
using System.Globalization;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Helpers;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public abstract class ValueConverter<TSource, TTarget, TParameter> : IValueConverter
    {
        protected abstract TTarget Convert(TSource value, Type targetType, TParameter parameter, CultureInfo culture);
        protected abstract TSource ConvertBack(TTarget value, Type targetType, TParameter parameter, CultureInfo culture);

        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null && !(value is TSource))
                throw new InvalidCastException(string.Format(ResourcesHelper.FindResourceString("IValueConverterMessageSource"), value.GetType(), typeof(TSource)));
            if (parameter != null && !(parameter is TParameter))
                throw new InvalidCastException(string.Format(ResourcesHelper.FindResourceString("IValueConverterMessageParameter"), parameter.GetType(), typeof(TParameter)));

            return Convert((TSource)value, targetType, (TParameter)parameter, culture);
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null && !(value is TTarget))
                throw new InvalidCastException(string.Format(ResourcesHelper.FindResourceString("IValueConverterMessageSource"), value.GetType(), typeof(TSource)));
            if (parameter != null && !(parameter is TParameter))
                throw new InvalidCastException(string.Format(ResourcesHelper.FindResourceString("IValueConverterMessageParameter"), parameter.GetType(), typeof(TParameter)));

            return ConvertBack((TTarget)value, targetType, (TParameter)parameter, culture);
        }
    }

    public abstract class ValueConverter<TSourceTarget> : ValueConverter<TSourceTarget, TSourceTarget> { }
    public abstract class ValueConverter<TSource, TTarget> : ValueConverter<TSource, TTarget, object> { }
}
