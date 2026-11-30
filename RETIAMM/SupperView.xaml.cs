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
using RETIAMM.Device;
using RETIAMM.Contracts.Devices;

namespace RETIAMM
{
    /// <summary>
    /// Interaction logic for SupperView.xaml
    /// </summary>
    public partial class SupperView : DeviceBaseUserControl
    {
        public SupperView()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {

        }
    }
}
