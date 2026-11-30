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
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Device.Controls.Alarms;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for AlarmSensorConfigurationBoxUserControl.xaml
    /// </summary>
    public partial class AlarmSensorConfigurationBoxUserControl : UserControl
    {
        public AlarmSensorConfigurationBoxUserControl()
        {
            InitializeComponent();
        }

        public AlarmSensorConfigurationBoxUserControl(IDeviceModel model) : this()
        {
            spContent.Children.Clear();

            spContent.Children.Add(new AlarmConfigSensorsUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return AlarmConfigSensorsUserControl.Supports(model);
        }
    }
}
