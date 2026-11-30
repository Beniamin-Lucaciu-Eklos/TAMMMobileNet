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
    /// Interaction logic for PhysicalChannelInformationPlan3BoxWriteUserControl.xaml
    /// </summary>
    public partial class PhysicalChannelInformationPlan3BoxWriteUserControl : UserControl
    {
        public PhysicalChannelInformationPlan3BoxWriteUserControl()
        {
            InitializeComponent();
        }

        public PhysicalChannelInformationPlan3BoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (PhysicalChannelInformationPlan3WriteUserControl.Supports(model))
                spContent.Children.Add(new PhysicalChannelInformationPlan3WriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return PhysicalChannelInformationPlan3WriteUserControl.Supports(model);
        }
    }
}