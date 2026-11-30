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
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Boxes;
using RETIAMM.Common;
using RETIAMM.CustomUI;

namespace RETIAMM.Device.Views.Datalogger
{
    /// <summary>
    /// Interaction logic for AdvancedSettingsForDataloggerView.xaml
    /// </summary>
    public partial class AdvancedSettingsForDataloggerView : DeviceBaseUserControl
    {
        public AdvancedSettingsForDataloggerView()
            : base()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            try
            {
                generalDeviceActivity.ClearContent();
                digitalIODeviceActivity.ClearContent();
                analysisDataDeviceActivity.ClearContent();
                calibrationDeviceActivity.ClearContent();

                generalDeviceActivity.HideConfigurationBox();
                digitalIODeviceActivity.HideConfigurationBox();
                analysisDataDeviceActivity.HideConfigurationBox();
                calibrationDeviceActivity.HideConfigurationBox();

                bool hasGeneralSettingsContent = false;

                if (MiniDLAdvancedSettingsGeneralInfoBoxWriteUserControl.Supports(device.Model))
                {
                    generalDeviceActivity.AddContent(new MiniDLAdvancedSettingsGeneralInfoBoxWriteUserControl());
                    hasGeneralSettingsContent = true;
                }

                if (MiniDLUnitMeasuresSettingsBoxWriteUserControl.Supports(device.Model))
                {
                    generalDeviceActivity.AddContent(new MiniDLUnitMeasuresSettingsBoxWriteUserControl());
                    hasGeneralSettingsContent = true;
                }

                if (AdvancedSettingsStatusBoxWriteUserControl.Supports(device.Model))
                {
                    generalDeviceActivity.AddContent(new AdvancedSettingsStatusBoxWriteUserControl(device.Model));
                    hasGeneralSettingsContent = true;
                }

                if (!hasGeneralSettingsContent)
                    tabGeneralSettings.Visibility = Visibility.Collapsed;

                bool hasDigitalIOContent = false;

                if (MiniDLDigitalInputsAlarmsAndEventsSettingsBoxWriteUserControl.Supports(device.Model))
                {
                    hasDigitalIOContent = true;
                    digitalIODeviceActivity.AddContent(new MiniDLDigitalInputsAlarmsAndEventsSettingsBoxWriteUserControl(device.Model));
                }

                if (MiniDLDigitalOutputsSettingsBoxWriteUserControl.Supports(device.Model))
                {
                    digitalIODeviceActivity.AddContent(new MiniDLDigitalOutputsSettingsBoxWriteUserControl());
                    hasDigitalIOContent = true;
                }

                if (!hasDigitalIOContent)
                    tabDigitalIO.Visibility = Visibility.Collapsed;

                if (MiniDLAnalysisDataSettingsBoxWriteUserControl.Supports(device.Model))
                {
                    analysisDataDeviceActivity.AddContent(new MiniDLAnalysisDataSettingsBoxWriteUserControl(device.Model));
                }
                else
                {
                    tabAnalysisData.Visibility = Visibility.Collapsed;
                }

                if (MiniDLCalibrationBoxWriteUserControl.Supports(device.Model))
                {
                    calibrationDeviceActivity.AddContent(new MiniDLCalibrationBoxWriteUserControl(device.Model));
                }
                else
                {
                    tabCalibration.Visibility = Visibility.Collapsed;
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
