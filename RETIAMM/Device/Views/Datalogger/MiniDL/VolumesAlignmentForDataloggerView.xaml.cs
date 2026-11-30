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

namespace RETIAMM.Device.Views.Datalogger
{
    /// <summary>
    /// Interaction logic for VolumesAlignmentForDataloggerView.xaml
    /// </summary>
    public partial class VolumesAlignmentForDataloggerView : DeviceBaseUserControl
    {
        public VolumesAlignmentForDataloggerView() : base()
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
