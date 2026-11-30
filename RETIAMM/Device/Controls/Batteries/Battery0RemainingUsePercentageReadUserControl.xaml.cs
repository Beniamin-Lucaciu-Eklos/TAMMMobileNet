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
using RETIAMM.Common.Devices;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Device.Controls.Batteries
{
    /// <summary>
    /// Interaction logic for Battery0RemainingUsePercentageReadUserControl.xaml
    /// </summary>
    public partial class Battery0RemainingUsePercentageReadUserControl : UserControl
    {
        public Battery0RemainingUsePercentageReadUserControl()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBattery0RemainingUsePercentageSupported(model);
        }
    }
}