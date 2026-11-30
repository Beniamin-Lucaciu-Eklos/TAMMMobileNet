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
using RETIAMM.Device.Controls.Readings;
using RETIAMM.Device.Boxes;

namespace RETIAMM.Device.Views.Datalogger
{
    /// <summary>
    /// Interaction logic for FirmwareUpdateView.xaml
    /// </summary>
    public partial class DataReadingsMainForDataloggerView : DeviceBaseUserControl
    {
        public DataReadingsMainForDataloggerView() : base()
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

                if (DataReadingDownloadedInfoBoxReadUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new DataReadingDownloadedInfoBoxReadUserControl(device.Model));

                if (DataReadingBoxDownloadWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new DataReadingBoxDownloadWriteUserControl(device.Model));            
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}