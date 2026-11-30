using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Communication;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for NetworkStatusFiorentiniNBIoTUserControl.xaml
    /// </summary>
    public partial class NetworkStatusUserControl : UserControl
    {
        public NetworkStatusUserControl()
        {
            InitializeComponent();
        }

        public NetworkStatusUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (PP4ModemStatusReadUserControl.Supports(model))
                spContent.Children.Add(new PP4ModemStatusReadUserControl());

            if (NetworkStatusConnectionStateReadUserControl.Supports(model))
                spContent.Children.Add(new NetworkStatusConnectionStateReadUserControl());

            if (NetworkStatusOrphanStateReadUserControl.Supports(model))
                spContent.Children.Add(new NetworkStatusOrphanStateReadUserControl());

            if (NetworkStatusStrategyReadUserControl.Supports(model))
                spContent.Children.Add(new NetworkStatusStrategyReadUserControl());

            if (NetworkStatusCommunicationSessionReadUserControl.Supports(model))
                spContent.Children.Add(new NetworkStatusCommunicationSessionReadUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return PP4ModemStatusReadUserControl.Supports(model)
                || NetworkStatusConnectionStateReadUserControl.Supports(model)
                || NetworkStatusOrphanStateReadUserControl.Supports(model)
                || NetworkStatusStrategyReadUserControl.Supports(model)
                || NetworkStatusCommunicationSessionReadUserControl.Supports(model);
        }
    }
}
