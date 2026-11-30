using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Markup;
using System.Windows.Data;
using System.Windows;

namespace RETIAMM.MVVM.ModernUI.Converters
{
    public class ArithmeticalConverter : IMultiValueConverter
    {
        private const string Addition = "+";
        private const string Subtraction = "-";
        private const string Multiplication= "*";
        private const string Division = "/";

        private Func<double, double, double> AdditionOperation = (x, y) => x + y;
        private Func<double, double, double> SubtractionOperation = (x, y) => x - y;
        private Func<double, double, double> MultiplicationOperation = (x, y) => x * y;
        private Func<double, double, double> DivisionOperation = (x, y) => x % y;       
        
        public object Convert(object[] values, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            double leftValue = System.Convert.ToDouble(values[0]);
            string operation = values[1] as string;
            double rigthValue = System.Convert.ToDouble(values[2]);

            switch (operation)
            {
                case Addition:
                    return AdditionOperation(leftValue, rigthValue);
                case Subtraction:
                    return SubtractionOperation(leftValue, rigthValue);
                case Multiplication:
                     return MultiplicationOperation(leftValue, rigthValue);
                case Division:
                     return DivisionOperation(leftValue, rigthValue);
                default:
                    break;
            }

            return DependencyProperty.UnsetValue;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
