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
using RETIAMM.Device.Controls.Status;
using RETIAMM.Device.Controls.Readings;

namespace RETIAMM.Device.Controls.Diagnostics
{
    /// <summary>
    /// Interaction logic for ReadControlCurrentDiagnosticUnitsGatewayUserControl.xaml
    /// </summary>
    public partial class CurrentDiagnosticUnitsGatewayReadUserControl : UserControl
    {
        public CurrentDiagnosticUnitsGatewayReadUserControl()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsCurrentDiagnosticUnitsGatewaySupported(model);
        }
    }
}
