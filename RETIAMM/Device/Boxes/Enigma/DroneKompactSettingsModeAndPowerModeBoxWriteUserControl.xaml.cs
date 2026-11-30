using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Enigma.DroneKompact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace RETIAMM.Device.Boxes.Enigma
{
    /// <summary>
    /// Interaction logic for DroneKompactSettingsModeAndPowerModeBoxWriteUserControl.xaml
    /// </summary>
    public partial class DroneKompactSettingsModeAndPowerModeBoxWriteUserControl : UserControl
    {
        public DroneKompactSettingsModeAndPowerModeBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public DroneKompactSettingsModeAndPowerModeBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (DeviceOperationModeWriteUserControl.Supports(model))
                spContent.Children.Add(new DeviceOperationModeWriteUserControl());

            if (DevicePowerModeWriteUserControl.Supports(model))
                spContent.Children.Add(new DevicePowerModeWriteUserControl());

            if (ExternalPowerSupplyTipologyWriteUserControl.Supports(model))
                spContent.Children.Add(new ExternalPowerSupplyTipologyWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return DeviceOperationModeWriteUserControl.Supports(model)
                || DevicePowerModeWriteUserControl.Supports(model)
                || ExternalPowerSupplyTipologyWriteUserControl.Supports(model);
        }
    }
}