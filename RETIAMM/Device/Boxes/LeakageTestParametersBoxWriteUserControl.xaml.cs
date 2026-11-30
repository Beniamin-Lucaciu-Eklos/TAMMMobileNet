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
using RETIAMM.Device.Controls.Valve;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for LeakageTestParametersBoxWriteUserControl.xaml
    /// </summary>
    public partial class LeakageTestParametersBoxWriteUserControl : UserControl
    {
        public LeakageTestParametersBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public LeakageTestParametersBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (LeakageTestDurationWriteUserControl.Supports(model))
                spContent.Children.Add(new LeakageTestDurationWriteUserControl());

            if (LeakageTestFlowWriteUserControl.Supports(model))
                spContent.Children.Add(new LeakageTestFlowWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return LeakageTestDurationWriteUserControl.Supports(model)
                    || LeakageTestFlowWriteUserControl.Supports(model);
        }
    }
}