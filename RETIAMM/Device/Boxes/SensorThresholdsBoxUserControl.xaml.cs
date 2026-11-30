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
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Devices;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for SensorThresholdsBoxUserControl.xaml
    /// </summary>
    public partial class SensorThresholdsBoxUserControl : UserControl
    {
        public SensorThresholdsBoxUserControl()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsMiniDLSupported(model);
        }
    }
}
