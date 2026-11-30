using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Controls;
using RETIAMM.Device.Controls.GeneralInformations;
using RETIAMM.Device.Boxes;
using RETIAMM.MVVM.ModernUI.Controls;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Device.Boxes.Enigma;
using RETIAMM.Device.Controls.Enigma.DroneKompact;

namespace RETIAMM.Device.Views.Enigma.DroneKompact
{
    /// <summary>
    /// Interaction logic for NewInstallationForDroneKompactView.xaml
    /// </summary>
    public partial class NewInstallationForDroneKompactView : DeviceBaseUserControl
    {
        public NewInstallationForDroneKompactView()
            : base()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            try
            {
                ucDeviceActivity.ClearContent();
                ucDeviceActivity.HideConfigurationBox();
                dpCommands.Children.Clear();

                if (GeneralInformationsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new GeneralInformationsBoxWriteUserControl(device.Model));

                if (AddressesSettingsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new AddressesSettingsBoxWriteUserControl(device.Model));

                if (GprsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new GprsBoxWriteUserControl(device.Model));

                if (SimBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new SimBoxWriteUserControl(device.Model));

                if (WakeUpBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new WakeUpBoxWriteUserControl(device.Model));

                if (InstallationSettingsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new InstallationSettingsBoxWriteUserControl(device.Model));

                if (ChannelsConfigurationForDroneKompactBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new ChannelsConfigurationForDroneKompactBoxWriteUserControl());

                if (UIDeviceRules.IsPostCardSMSDeviceActivitySupported(device.Model))
                {
                    var btnPostcardSMS = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonPostCardSMSStyle"));
                    dpCommands.Children.Add(btnPostcardSMS);
                }

                if (UIDeviceRules.IsEnigmaModemDiagnosticsRealTimeSupported(device.Model))
                {
                    var btnShowModemDiagnosticsRealTime = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarShowModemDiagnosticsRealTimeStyle"));
                    dpCommands.Children.Add(btnShowModemDiagnosticsRealTime);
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
