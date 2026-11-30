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
    /// Interaction logic for CommunicationBoxWriteUserControl.xaml
    /// </summary>
    public partial class CommunicationBoxWriteUserControl : UserControl
    {
        public CommunicationBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public CommunicationBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (HostAddressWriteUserControl.Supports(model))
                spContent.Children.Add(HostAddressWriteUserControl.Create("HostAddress"));

            bool isClient1Supported = Client1WriteUserControl.Supports(model);
            bool isClient2Supported = Client2WriteUserControl.Supports(model);

            if (isClient1Supported)
                spContent.Children.Add(new Client1WriteUserControl());

            if (isClient2Supported)
            {
                Client2WriteUserControl ucClient2 = new Client2WriteUserControl();

                if (isClient1Supported)
                    ucClient2.Margin = new Thickness(0, 25, 0, 0);

                spContent.Children.Add(ucClient2);
            }

            if (JanzInternalIpPortReferenceWriteUserControl.Supports(model))
                spContent.Children.Add(new JanzInternalIpPortReferenceWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            bool isClient1Supported = Client1WriteUserControl.Supports(model);
            bool isClient2Supported = Client2WriteUserControl.Supports(model);

            return HostAddressWriteUserControl.Supports(model)
                || isClient1Supported
                || isClient2Supported
                || JanzInternalIpPortReferenceWriteUserControl.Supports(model);
        }
    }
}
