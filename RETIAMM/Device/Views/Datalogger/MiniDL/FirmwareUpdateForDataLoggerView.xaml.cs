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
using RETIAMM.Device.Boxes;

namespace RETIAMM.Device.Views.Datalogger
{
    /// <summary>
    /// Interaction logic for FirmwareUpdateForDataloggerView.xaml
    /// </summary>
    public partial class FirmwareUpdateForDataloggerView : DeviceBaseUserControl
    {
        public FirmwareUpdateForDataloggerView()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            ucDeviceActivity.ClearContent();
            dpCommands.Children.Clear();
            ucDeviceActivity.HideConfigurationBox();

            try
            {
                if (UpdateFirmwareBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new UpdateFirmwareBoxWriteUserControl(device.Model));
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}