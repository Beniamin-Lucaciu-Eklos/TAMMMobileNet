using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Boxes.Enigma;
using RETIAMM.MVVM.ModernUI.Controls;
using System.Windows;
using RETIAMM.MVVM.Helpers;

namespace RETIAMM.Device.Views.Enigma.DroneKompact
{
    /// <summary>
    /// Interaction logic for FirmwareUpdateForMeterView.xaml
    /// </summary>
    public partial class FirmwareUpdateForDroneKompactView : DeviceBaseUserControl
    {
        public FirmwareUpdateForDroneKompactView()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            ucDeviceActivity.ClearContent();
            ucDeviceActivity.HideConfigurationBox();
            dpCommands.Children.Clear();

            try
            {
                if (UpdateFirmwareForEnigmaBoxUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new UpdateFirmwareForEnigmaBoxUserControl(device.Model));

                if (UIDeviceRules.IsEnigmaRestorePreviousFirmwareVersionSupported(device.Model))
                {
                    var btnRestorePreviousFirmwareVersion = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonRestorePreviousFirmwareVersionStyle"));
                    dpCommands.Children.Add(btnRestorePreviousFirmwareVersion);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}