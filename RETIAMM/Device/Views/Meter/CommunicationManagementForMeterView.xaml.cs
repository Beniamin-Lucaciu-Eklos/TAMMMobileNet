using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Boxes;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.ModernUI.Controls;
using System;
using System.Windows;

namespace RETIAMM.Device.Views.Meter
{
    /// <summary>
    /// Interaction logic for CommunicationManagementForMeterView.xaml
    /// </summary>
    public partial class CommunicationManagementForMeterView : DeviceBaseUserControl
    {
        public CommunicationManagementForMeterView() : base()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            ucDeviceActivity.ClearContent();
            dpCommands.Children.Clear();

            try
            {
                if (SettingsOnOpenedValveBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new SettingsOnOpenedValveBoxWriteUserControl(device.Model));

                if (SettingsOnClosedValveBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new SettingsOnClosedValveBoxWriteUserControl(device.Model));

                if (SettingsOnOrphanStateBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new SettingsOnOrphanStateBoxWriteUserControl(device.Model));

                if (WakeUpBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new WakeUpBoxWriteUserControl(device.Model, true));

                if (SimBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new SimBoxWriteUserControl(device.Model));

                if (GprsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new GprsBoxWriteUserControl(device.Model));

                if (CommunicationBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new CommunicationBoxWriteUserControl(device.Model));

                if (PhysicalChannelInformationPlanBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new PhysicalChannelInformationPlanBoxWriteUserControl(device.Model));

                if (CommunicationWithGatewayBoxUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new CommunicationWithGatewayBoxUserControl(device.Model));

                if (UIDeviceRules.IsCommunicationTestSupported(device.Model))
                {
                    var btnCommunicationTest = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonCommunicationTestStyle"));
                    dpCommands.Children.Add(btnCommunicationTest);
                }

                if (UIDeviceRules.IsSacCommunicationTestWithCommunicationParametersSupported(device.Model))
                {
                    var btnSacCommunicationTestWithCommunicationParameters = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonSacCommunicationTestWithCommunicationParametersStyle"));
                    dpCommands.Children.Add(btnSacCommunicationTestWithCommunicationParameters);
                }

                if (UIDeviceRules.IsPM1PushSupported(device.Model))
                {
                    var btnPM1Push = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonPM1PushDataStyle"));
                    dpCommands.Children.Add(btnPM1Push);
                }

                if (UIDeviceRules.IsPM1AffiliationSupported(device.Model))
                {
                    var btnPM1Affiliation = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonPM1AffiliationStyle"));
                    dpCommands.Children.Add(btnPM1Affiliation);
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