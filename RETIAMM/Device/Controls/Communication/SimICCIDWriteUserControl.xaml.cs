using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Device.Controls.Communication
{
    /// <summary>
    /// Interaction logic for SimICCIDWriteUserControl.xaml
    /// </summary>
    public partial class SimICCIDWriteUserControl : UserControl
    {
        public SimICCIDWriteUserControl()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsSimICCIDSupported(model);
        }
    }
}