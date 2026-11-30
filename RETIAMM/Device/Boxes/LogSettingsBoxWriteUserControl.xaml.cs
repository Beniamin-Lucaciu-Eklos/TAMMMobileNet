using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Controls.Enigma.DroneKompact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for LogSettingsBoxWriteUserControl.xaml
    /// </summary>
    public partial class LogSettingsBoxWriteUserControl : UserControl
    {
        public LogSettingsBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public LogSettingsBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            try
            {
                spContent.Children.Clear();

                if (ContinuousLogEnableChannelsConfigurationForDroneKompactWriteUserControl.Supports(model))
                    spContent.Children.Add(new ContinuousLogEnableChannelsConfigurationForDroneKompactWriteUserControl());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return ContinuousLogEnableChannelsConfigurationForDroneKompactWriteUserControl.Supports(model);
        }
    }
}
