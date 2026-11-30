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
using RETIAMM.Device.Controls.Communication;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for PhysicalChannelInformationPlan6BoxWriteUserControl.xaml
    /// </summary>
    public partial class PhysicalChannelInformationPlan6BoxWriteUserControl : UserControl
    {
        public PhysicalChannelInformationPlan6BoxWriteUserControl()
        {
            InitializeComponent();
        }

        public PhysicalChannelInformationPlan6BoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (PhysicalChannelInformationPlan6WriteUserControl.Supports(model))
                spContent.Children.Add(new PhysicalChannelInformationPlan6WriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return PhysicalChannelInformationPlan6WriteUserControl.Supports(model);
        }
    }
}