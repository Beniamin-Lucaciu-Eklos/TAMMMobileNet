using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Billing;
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
    /// Interaction logic for VolumesAlignmentExplorerPlusBoxReadUserControl.xaml
    /// </summary>
    public partial class VolumesAlignmentExplorerPlusBoxReadUserControl : UserControl
    {
        public VolumesAlignmentExplorerPlusBoxReadUserControl()
        {
            InitializeComponent();
        }

        public VolumesAlignmentExplorerPlusBoxReadUserControl(IDeviceModel model) : this()
        {
            if (VmsFiorentiniExplorerPlusReadUserControl.Supports(model))
                spContent.Children.Add(new VmsFiorentiniExplorerPlusReadUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return VmsFiorentiniExplorerPlusReadUserControl.Supports(model);
        }
    }
}
