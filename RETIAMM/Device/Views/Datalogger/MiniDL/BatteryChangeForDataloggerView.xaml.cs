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
    /// Interaction logic for BatteryChangeForDataloggerView.xaml
    /// </summary>
    public partial class BatteryChangeForDataloggerView : DeviceBaseUserControl
    {
        public BatteryChangeForDataloggerView() : base()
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
                if (BatteryChangeAloneBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new BatteryChangeAloneBoxWriteUserControl(device.Model));

                if (BatteryChangeFiorentiniHMPrimaryBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new BatteryChangeFiorentiniHMPrimaryBoxWriteUserControl(device.Model));

                if (BatteryChangeFiorentiniHMCommModuleBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new BatteryChangeFiorentiniHMCommModuleBoxWriteUserControl(device.Model));
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}
