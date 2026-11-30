using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Boxes;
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

namespace RETIAMM.Device.Views.Meter
{
    /// <summary>
    /// Interaction logic for VolumesAlignmentForMeter.xaml
    /// </summary>
    public partial class VolumesAlignmentForMeterView : DeviceBaseUserControl
    {
        public VolumesAlignmentForMeterView() : base()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            try
            {
                ucDeviceActivity.ClearContent();
                dpCommands.Children.Clear();
                ucDeviceActivity.HideConfigurationBox();

                if (VolumesAlignmentExplorerPlusBoxReadUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new VolumesAlignmentExplorerPlusBoxReadUserControl(device.Model));

                if (VolumeSettingsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new VolumeSettingsBoxWriteUserControl(device.Model));
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}
