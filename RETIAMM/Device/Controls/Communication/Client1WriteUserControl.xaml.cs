using RETIAMM.Common.Devices;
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
    /// Interaction logic for Client1WriteUserControl.xaml
    /// </summary>
    public partial class Client1WriteUserControl : UserControl
    {
        public Client1WriteUserControl()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsClient1Supported(model);
        }
    }
}
