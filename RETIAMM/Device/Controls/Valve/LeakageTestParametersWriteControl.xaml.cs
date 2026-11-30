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
using RETIAMM.Common.Devices;

namespace RETIAMM.Device.Controls.Valve
{
    /// <summary>
    /// Interaction logic for LeakageTestParametersWriteControl.xaml
    /// </summary>
    public partial class LeakageTestParametersWriteControl : DeviceBaseUserControl
    {
        public LeakageTestParametersWriteControl() : base()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            spContent.Children.Clear();
        }
    }
}
