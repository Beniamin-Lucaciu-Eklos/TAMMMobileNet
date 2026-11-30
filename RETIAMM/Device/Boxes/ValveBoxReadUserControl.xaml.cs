using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Valve;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for ValveBoxReadUserControl.xaml
    /// </summary>
    public partial class ValveBoxReadUserControl : UserControl
    {
        public ValveBoxReadUserControl()
        {
            InitializeComponent();
        }

        public ValveBoxReadUserControl(IDeviceModel model) 
            : this()
        {
            spContent.Children.Clear();

            if (ValveOutputStateReadUserControl.Supports(model))
                spContent.Children.Add(new ValveOutputStateReadUserControl());

            if (ValveClosureCauseReadingUserControl.Supports(model))
                spContent.Children.Add(new ValveClosureCauseReadingUserControl());

            if (ValveControlStateReadUserControl.Supports(model))
                spContent.Children.Add(new ValveControlStateReadUserControl());

            }

        public static bool Supports(IDeviceModel model)
        {
            return ValveOutputStateReadUserControl.Supports(model)
                    || ValveControlStateReadUserControl.Supports(model)
                    || ValveClosureCauseReadingUserControl.Supports(model);
        }
    }
}
