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
using RETIAMM.MVVM.ModernUI.Controls;
using RETIAMM.Resources;
using RETIAMM.BL.Settings;

namespace RETIAMM.Device.Views.Meter
{
    /// <summary>
    /// Interaction logic for DataReadingsMainForMeterView.xaml
    /// </summary>
    public partial class DataReadingsMainForMeterView : DeviceBaseUserControl
    {
        public DataReadingsMainForMeterView()
            : base()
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

                if (CFGNEGDB.IsDataReadingsModuleEnabled(App.UserContext.IDN))
                {
                    var btnExportToCsv = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("UWPCommandBarButtonExportToCsvStyle"));
                    dpCommands.Children.Add(btnExportToCsv);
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