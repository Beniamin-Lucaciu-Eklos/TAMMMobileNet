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
    /// Interaction logic for BatteryChangeForMeterView.xaml
    /// </summary>
    public partial class BatteryChangeForMeterView : DeviceBaseUserControl
    {
        public BatteryChangeForMeterView() : base()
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

                if (BatteryChangeDLMSUniTSBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new BatteryChangeDLMSUniTSBoxWriteUserControl(device.Model));

                if (BatteryChangeItronGallusCellBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new BatteryChangeItronGallusCellBoxWriteUserControl(device.Model));

                if (BatteryChangeSiconiaNBIoTCommModuleBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new BatteryChangeSiconiaNBIoTCommModuleBoxWriteUserControl(device.Model));
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}
