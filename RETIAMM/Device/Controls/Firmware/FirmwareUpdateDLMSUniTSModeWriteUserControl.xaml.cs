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

namespace RETIAMM.Device.Controls.Firmware
{
    /// <summary>
    /// Interaction logic for FirmwareUpdateDLMSUniTSModeWriteUserControl.xaml
    /// </summary>
    public partial class FirmwareUpdateDLMSUniTSModeWriteUserControl : UserControl
    {
        public FirmwareUpdateDLMSUniTSModeWriteUserControl()
        {
            InitializeComponent();
        }
        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsFirmwareUpdateUniTSManagementSupported(model)
                    || UIDeviceRules.IsFirmwareUpdateUniTSInstallerMaintainerSupported(model);
        }
    }
}
