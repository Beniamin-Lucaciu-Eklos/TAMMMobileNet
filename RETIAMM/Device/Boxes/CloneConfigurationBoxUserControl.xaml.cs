using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.CloneConfiguration;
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
    /// Interaction logic for CloneConfigurationBoxUserControl.xaml
    /// </summary>
    public partial class CloneConfigurationBoxUserControl : UserControl
    {
        public CloneConfigurationBoxUserControl()
        {
            InitializeComponent();
        }

        public CloneConfigurationBoxUserControl(IDeviceModel model) : this()
        {
            spContent.Children.Add(new CloneSettingsWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return true;
        }

    }
}