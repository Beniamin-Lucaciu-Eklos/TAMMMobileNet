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

namespace RETIAMM.Device.Controls.Firmware
{
    /// <summary>
    /// Interaction logic for FirmwareUpdatePreProtectedMessageWriteUserControl.xaml
    /// </summary>
    public partial class FirmwareUpdatePreProtectedMessageWriteUserControl : UserControl
    {
        public FirmwareUpdatePreProtectedMessageWriteUserControl()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsFirmwareUpdateTransferModeSupported(model)
                    || UIDeviceRules.IsFirmwareUpdateUniTSInstallerMaintainerSupported(model);
        }
    }
}
