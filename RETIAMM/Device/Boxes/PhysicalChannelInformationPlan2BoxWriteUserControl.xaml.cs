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
    /// Interaction logic for PhysicalChannelInformationPlan2BoxWriteUserControl.xaml
    /// </summary>
    public partial class PhysicalChannelInformationPlan2BoxWriteUserControl : UserControl
    {
        public PhysicalChannelInformationPlan2BoxWriteUserControl()
        {
            InitializeComponent();
        }

        public PhysicalChannelInformationPlan2BoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (PhysicalChannelInformationPlan2WriteUserControl.Supports(model))
                spContent.Children.Add(new PhysicalChannelInformationPlan2WriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return PhysicalChannelInformationPlan2WriteUserControl.Supports(model);
        }
    }
}