using RETIAMM.MVVM.ModernUI.Controls.Helpers;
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

namespace RETIAMM.CustomUI
{
    /// <summary>
    /// Interaction logic for DateIntervalUserControl.xaml
    /// </summary>
    public partial class DateIntervalUserControl : UserControl
    {
        private const string MonthYearFormat = "MM/yyyy";

        public DateIntervalUserControl()
        {
            InitializeComponent();
        }

        public bool UseMonthYearPickers
        {
            get { return (bool)GetValue(UseMonthYearPickersProperty); }
            set { SetValue(UseMonthYearPickersProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsMonthYearDatePickers.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty UseMonthYearPickersProperty =
            DependencyProperty.Register("UseMonthYearPickers", typeof(bool), typeof(DateIntervalUserControl), new PropertyMetadata(false, OnUseForMonthYearPickersPropertyChanged));

        private static void OnUseForMonthYearPickersPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var ucDateIntervalUserControl = d as DateIntervalUserControl;
            if(ucDateIntervalUserControl.UseMonthYearPickers)
                ucDateIntervalUserControl.AssignMonthYearPickers();
        }

        private void AssignMonthYearPickers()
        {
            DatePickerHelper.SetIsMonthYear(dtFrom, true);
            DatePickerHelperDateFormat.SetDateFormat(dtFrom, MonthYearFormat);

            DatePickerHelper.SetIsMonthYear(dtTo, true);
            DatePickerHelperDateFormat.SetDateFormat(dtTo, MonthYearFormat);
        }
    }
}
