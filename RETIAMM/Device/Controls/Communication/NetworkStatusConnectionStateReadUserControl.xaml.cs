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

namespace RETIAMM.Device.Controls.Communication
{
    /// <summary>
    /// Interaction logic for NetworkStatusConnectionStateReadUserControl.xaml
    /// </summary>
    public partial class NetworkStatusConnectionStateReadUserControl : UserControl
    {
        public NetworkStatusConnectionStateReadUserControl()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsNetworkStatusConnectionStateSupported(model);
        }
    }
}
