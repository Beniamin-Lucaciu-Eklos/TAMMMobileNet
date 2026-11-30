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
using RETIAMM.Device.Controls.Boxes;

namespace RETIAMM.Device.Views.Meter
{
    /// <summary>
    /// Interaction logic for NewInstallationForMeterView.xaml
    /// </summary>
    public partial class NewInstallationForMeterView : DeviceBaseUserControl
    {
        public NewInstallationForMeterView() : base()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            try
            {
                ucDeviceActivity.ClearContent();
                dpCommands.Children.Clear();

                if (GeneralInformationsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new GeneralInformationsBoxWriteUserControl(device.Model));

                if (VolumetricCorrectionBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new VolumetricCorrectionBoxWriteUserControl(device.Model));

                if (SettingsOnOpenedValveBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new SettingsOnOpenedValveBoxWriteUserControl(device.Model));

                if (SettingsOnClosedValveBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new SettingsOnClosedValveBoxWriteUserControl(device.Model));

                if (SettingsOnOrphanStateBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new SettingsOnOrphanStateBoxWriteUserControl(device.Model));

                if (WakeUpBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new WakeUpBoxWriteUserControl(device.Model));

                if (SimBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new SimBoxWriteUserControl(device.Model));

                if (GprsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new GprsBoxWriteUserControl(device.Model));

                if (CommunicationBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new CommunicationBoxWriteUserControl(device.Model));

                if (InstallationSettingsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new InstallationSettingsBoxWriteUserControl(device.Model));               

                if (UIDeviceRules.IsCommunicationTestSupported(device.Model))
                {
                    var btnCommunicationTest = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonCommunicationTestStyle"));
                    dpCommands.Children.Add(btnCommunicationTest);
                }

                if (UIDeviceRules.IsSacCommunicationTestWithCommunicationParametersSupported(device.Model))
                {
                    var btnCommunicationTest = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonSacCommunicationTestWithCommunicationParametersStyle"));
                    dpCommands.Children.Add(btnCommunicationTest);
                }

                if (UIDeviceRules.IsPM1AffiliationSupported(device.Model))
                {
                    var btnPM1Affiliation = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonPM1AffiliationStyle"));
                    dpCommands.Children.Add(btnPM1Affiliation);
                }

                if (GasAnalysisDataBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new GasAnalysisDataBoxWriteUserControl(device.Model));

                if (LoggingSettingsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new LoggingSettingsBoxWriteUserControl(device.Model));
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}