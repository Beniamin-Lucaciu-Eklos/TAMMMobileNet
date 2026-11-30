using RETIAMM.Contracts.Devices;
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

namespace RETIAMM.Device.Controls.Enigma.DroneKompact
{
    /// <summary>
    /// Interaction logic for ContinuousLogEnableChannelsConfigurationForDroneKompactWriteUserControl.xaml
    /// </summary>
    public partial class ContinuousLogEnableChannelsConfigurationForDroneKompactWriteUserControl : UserControl
    {
        public ContinuousLogEnableChannelsConfigurationForDroneKompactWriteUserControl()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsDroneKompactSupported(model);
        }
    }
}
