using RETIAMM.Contracts.Devices;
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

namespace RETIAMM.Device.Controls.WakeUp
{
    /// <summary>
    /// Interaction logic for WakeUp2WriteUserControl.xaml
    /// </summary>
    public partial class WakeUp2WriteUserControl : UserControl
    {
        public WakeUp2WriteUserControl()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsWakeUp2Supported(model);
        }
    }
}