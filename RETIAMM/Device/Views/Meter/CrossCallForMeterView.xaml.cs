using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Boxes;
using RETIAMM.Device.Controls.Communication;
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
    /// Interaction logic for CrossCallForMeterView.xaml
    /// </summary>
    public partial class CrossCallForMeterView : DeviceBaseUserControl
    {
        public CrossCallForMeterView() : base()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            ucDeviceActivity.ClearContent();
            dpCommands.Children.Clear();

            try
            {
                if (CrossCallSettingsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new CrossCallSettingsBoxWriteUserControl(device.Model));
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}
