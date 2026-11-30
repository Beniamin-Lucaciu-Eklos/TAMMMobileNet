using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.ComponentModel;
using RETIAMM.MVVM.Helpers;

namespace RETIAMM.CustomUI
{
    /// <summary>
    /// Interaction logic for DateTimePickerUC.xaml
    /// </summary>
    public partial class DatePickerUC : UserControl, IDataErrorInfo
    {
        public string DateTimeStringFormat
        {
            get { return (string)GetValue(DateTimeStringFormatProperty); }
            set { SetValue(DateTimeStringFormatProperty, value); }
        }

        // Using a DependencyProperty as the backing store for DateTimeStringFormat.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty DateTimeStringFormatProperty =
            DependencyProperty.Register("DateTimeStringFormat", typeof(string), typeof(DatePickerUC), new UIPropertyMetadata(string.Empty));

        public DateTime? DatePickerValue
        {
            get { return (DateTime?)GetValue(DatePickerValueProperty); }
            set { SetValue(DatePickerValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for DatePickerValue.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty DatePickerValueProperty =
            DependencyProperty.Register("DatePickerValue", typeof(DateTime?), typeof(DatePickerUC), new UIPropertyMetadata(null));


        public DatePickerUC()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        public string Error
        {
            get { return null; }
        }

        public string this[string columnName]
        {
            get { return DatePickerValue == null ? ResourcesHelper.UIMessage_ThisFiedIsRequired : null; }
        }
    }
}
