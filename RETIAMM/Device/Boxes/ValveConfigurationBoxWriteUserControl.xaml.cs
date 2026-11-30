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
using RETIAMM.Device.Controls.Valve;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for ValveConfigurationBoxUserControl.xaml
    /// </summary>
    public partial class ValveConfigurationBoxWriteUserControl : UserControl
    {
        public ValveConfigurationBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public ValveConfigurationBoxWriteUserControl(IDeviceModel model) : this()
        {
            spContent.Children.Clear();

            if (ValveConfigurationPGVWriteUserControl.Supports(model))
                spContent.Children.Add(new ValveConfigurationPGVWriteUserControl());

            if (ItronGallusValveConfigurationAdditionalSettingsWriteUserControl.Supports(model))
                spContent.Children.Add(new ItronGallusValveConfigurationAdditionalSettingsWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return ValveConfigurationPGVWriteUserControl.Supports(model)
                || ItronGallusValveConfigurationAdditionalSettingsWriteUserControl.Supports(model);
        }
    }
}
