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

namespace RETIAMM.Device.Controls.Clock
{
    /// <summary>
    /// Interaction logic for DaylightSavingsEnabledUserControl.xaml
    /// </summary>
    public partial class DaylightSavingsEnabledReadUserControl : UserControl
    {
        public DaylightSavingsEnabledReadUserControl()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsDaylightSavingsEnabledReadSupported(model);
        }
    }
}
