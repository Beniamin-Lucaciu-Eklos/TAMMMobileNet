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
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Controls;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Device.Controls.WakeUp;
using RETIAMM.Device.Controls.Communication;
using RETIAMM.Device.Boxes;
using RETIAMM.Device.Controls.Boxes;
using RETIAMM.MVVM.ModernUI.Controls;

namespace RETIAMM.Device.Views.Datalogger
{
    /// <summary>
    /// Interaction logic for NewInstallationForDataloggerView.xaml
    /// </summary>
    public partial class NewInstallationForDataloggerView : DeviceBaseUserControl
    {
        public NewInstallationForDataloggerView()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            ucDeviceActivity.ClearContent();
            dpCommands.Children.Clear();
            try
            {
                if (GeneralInformationsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new GeneralInformationsBoxWriteUserControl(device.Model));

                if (WakeUpBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new WakeUpBoxWriteUserControl(device.Model));

                if (SimBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new SimBoxWriteUserControl(device.Model));

                if (GprsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new GprsBoxWriteUserControl(device.Model));

                if (AddressesSettingsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new AddressesSettingsBoxWriteUserControl(device.Model));

                if (VolumetricCorrectionBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new VolumetricCorrectionBoxWriteUserControl(device.Model));

                if (AlarmSensorConfigurationBoxUserControl.Supports(device.Model))
                   ucDeviceActivity.AddContent(new AlarmSensorConfigurationBoxUserControl(device.Model));

                if (SensorThresholdsBoxUserControl.Supports(device.Model))
                   ucDeviceActivity.AddContent(new SensorThresholdsBoxUserControl());

                if (DataLoggerDatabaseSettingsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new DataLoggerDatabaseSettingsBoxWriteUserControl());

                if (MiniDLAnalysisDataSettingsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new MiniDLAnalysisDataSettingsBoxWriteUserControl(device.Model));

                if (UIDeviceRules.IsCommunicationTestSupported(device.Model))
                {
                    var btnCommunicationTest = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonCommunicationTestStyle"));
                    dpCommands.Children.Add(btnCommunicationTest);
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