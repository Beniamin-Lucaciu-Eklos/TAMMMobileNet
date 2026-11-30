using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Supply;
using RETIAMM.Device.Controls.Valve;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for SupplyBoxReadUserControl.xaml
    /// </summary>
    public partial class SupplyBoxReadUserControl : UserControl
    {
        public SupplyBoxReadUserControl()
        {
            InitializeComponent();
        }

        public SupplyBoxReadUserControl(IDeviceModel model) 
            : this()
        {
            spContent.Children.Clear();

            if (SupplyOutputStateReadUserControl.Supports(model))
                spContent.Children.Add(new SupplyOutputStateReadUserControl());

            if (SupplyControlStateReadUserControl.Supports(model))
                spContent.Children.Add(new SupplyControlStateReadUserControl());

            }

        public static bool Supports(IDeviceModel model)
        {
            return SupplyOutputStateReadUserControl.Supports(model)
                    || SupplyControlStateReadUserControl.Supports(model);
        }
    }
}
