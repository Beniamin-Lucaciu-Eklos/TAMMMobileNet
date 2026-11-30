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
using RETIAMM.Device.Controls.Batteries;
using RETIAMM.Device.Controls;
using System.Windows.Controls.Primitives;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for BatteryChangeFiorentiniHMCommModuleBoxWriteUserControl.xaml
    /// </summary>
    public partial class BatteryChangeFiorentiniHMCommModuleBoxWriteUserControl : UserControl
    {
        public BatteryChangeFiorentiniHMCommModuleBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public BatteryChangeFiorentiniHMCommModuleBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (BatteryChangeFiorentiniHMCommModuleWriteUserControl.Supports(model))
                spContent.Children.Add(new BatteryChangeFiorentiniHMCommModuleWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return BatteryChangeFiorentiniHMCommModuleWriteUserControl.Supports(model);
        }
    }
}