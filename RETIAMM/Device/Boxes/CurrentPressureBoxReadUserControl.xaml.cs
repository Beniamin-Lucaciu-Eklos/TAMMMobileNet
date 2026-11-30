using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Sensors;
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

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for CurrentPressureBoxUserControl.xaml
    /// </summary>
    public partial class CurrentPressureBoxReadUserControl : UserControl
    {
        public CurrentPressureBoxReadUserControl()
        {
            InitializeComponent();
        }

        public CurrentPressureBoxReadUserControl(IDeviceModel model) : this()
        {
            if (Sensor1ReadUserControl.Supports(model))
                spContent.Children.Add(new Sensor1ReadUserControl());
            if (Sensor2ReadUserControl.Supports(model))
                spContent.Children.Add(new Sensor2ReadUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return Sensor1ReadUserControl.Supports(model)
                || Sensor2ReadUserControl.Supports(model);
        }
    }
}
