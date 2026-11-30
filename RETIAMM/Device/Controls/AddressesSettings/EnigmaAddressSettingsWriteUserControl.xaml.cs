using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace RETIAMM.Device.Controls.AddressesSettings
{
    /// <summary>
    /// Interaction logic for EnigmaAddressSettingsWriteUserControl.xaml
    /// </summary>
    public partial class EnigmaAddressSettingsWriteUserControl : UserControl
    {
        public EnigmaAddressSettingsWriteUserControl()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsDroneKompactSupported(model);
        }
    }
}
